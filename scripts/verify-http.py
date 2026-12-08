#!/usr/bin/env python3
"""Real HTTP acceptance against an isolated, migrated MehrYar CRUD database.
Writes only synthetic acceptance records. Never run on a live business database.
"""
import argparse, getpass, http.client, json, os, subprocess, time, uuid
from pathlib import Path
from urllib.parse import urlsplit

ROOT=Path(__file__).resolve().parents[1]

def check(ok, message):
    if not ok: raise RuntimeError(message)

class Client:
    def __init__(self,url,mode):
        self.url=urlsplit(url); self.mode=mode; self.cookie=None
        check(self.url.scheme in ('http','https') and self.url.hostname and not self.url.path.strip('/'), 'Supply a root application URL')
        check(mode!='cloud' or self.url.scheme=='https','Cloud acceptance requires HTTPS')
        check(mode!='cloud-container' or self.url.hostname in ('127.0.0.1','localhost'),'Cloud-container mode is loopback-only')
        self.origin='https://mehryar.test' if mode=='cloud-container' else f'{self.url.scheme}://{self.url.netloc}'
    def call(self,path,method='GET',body=None,expected=200,authenticated=True,mutation_header=True,origin=None):
        headers={'Accept':'application/json'}
        if self.mode=='cloud-container': headers['Host']='mehryar.test'
        if authenticated and self.cookie:headers['Cookie']=self.cookie
        if mutation_header:headers['X-MehrYar-Request']='1'
        if method not in ('GET','HEAD','OPTIONS'):headers['Origin']=origin or self.origin
        if body is not None:headers['Content-Type']='application/json'
        cls=http.client.HTTPSConnection if self.url.scheme=='https' else http.client.HTTPConnection
        conn=cls(self.url.hostname,self.url.port,timeout=30)
        try:
            conn.request(method,path,body=json.dumps(body).encode() if body is not None else None,headers=headers)
            response=conn.getresponse(); raw=response.read(); status=response.status; self.headers=dict((k.lower(),v) for k,v in response.getheaders())
        finally: conn.close()
        allowed=expected if isinstance(expected,tuple) else (expected,)
        check(status in allowed,f'{method} {path}: expected {allowed}, received {status}')
        if path=='/api/v1/session/login' and status==200:
            cookie=self.headers.get('set-cookie',''); check(bool(cookie),'Missing session cookie')
            if self.mode.startswith('cloud'):
                check(cookie.startswith('__Host-MehrYar.Crud=') and 'secure' in cookie.lower() and 'httponly' in cookie.lower() and 'samesite=strict' in cookie.lower(),'Cloud cookie attributes missing')
            self.cookie=cookie.split(';',1)[0]
        if not raw:return None
        if 'json' in self.headers.get('content-type','').lower():return json.loads(raw)
        return raw
    def ready(self):
        for _ in range(90):
            try:
                data=self.call('/health/ready',authenticated=False)
                if data['status']=='Ready' and data['tables']==91:return
            except (OSError,RuntimeError,KeyError,TypeError):pass
            time.sleep(2)
        raise RuntimeError('Database/API readiness failed')
    def login(self,password):
        self.call('/api/v1/session/login','POST',{'password':password},authenticated=False)
        self.call('/api/v1/session')

def check_disposable_workflows(c):
    # These linked fixtures stay in the disposable acceptance database.
    units='/api/v1/organizational-units'
    fields={'name':'Acceptance unit','headName':'Test operator','economicId':uuid.uuid4().hex,'phone':'12345'}
    unit=c.call(units,'POST',fields,201)
    route=units+'/'+unit['id']
    fields['name']='Renamed acceptance unit'
    updated=c.call(route+'?version='+unit['version'],'PUT',fields)
    c.call(route+'?version='+unit['version'],'PUT',fields,409)
    c.call(route+'/deactivate?version='+unit['version'],'PATCH',expected=409)

    person_command='/api/v1/phase1/pages/learners/person'
    name='Command '+uuid.uuid4().hex
    body={'operationKey':str(uuid.uuid4()),'name':name}
    c.call(person_command,'POST',body,204)
    c.call(person_command,'POST',body,409)
    options=c.call('/api/v1/phase1/lookups/persons')
    matches=[option for option in options if option['label']==name]
    check(len(matches)==1,'A repeated operation must create exactly one person')
    target='/api/v1/records/people.persons/'+matches[0]['id']
    record=c.call(target)
    book=c.call('/api/v1/catalog/books_list','POST',{'section':'','data':{
        'code':uuid.uuid4().hex,'faName':'Acceptance book','buyPrice':25,'sellPrice':30}})
    center=c.call('/api/v1/centers','POST',{'unitId':unit['id'],'name':'Acceptance center',
        'managerName':'Synthetic operator','managerPhone':'12345','phone':'12345'},201)
    c.call(route+'/deactivate?version='+updated['version'],'PATCH',expected=409)
    def command(path, fields, status=204):
        c.call('/api/v1/phase1/pages/'+path,'POST',{'operationKey':str(uuid.uuid4()),**fields},status)
    def section(page, table):
        return next(x['rows'] for x in c.call('/api/v1/phase1/pages/'+page) if x['name']==table)
    command('book_requests/submit',{'center':center['id'],'book':book['id'],'qty':'4','note':name})
    request_id=next(x['id'] for x in section('book_requests','inventory.book_requests') if x['note']==name)
    command('book_requests/decide',{'request':request_id,'decision':'approved','reason':'Acceptance'})
    command('book_allocation/post',{'request':request_id})
    command('book_allocation/post',{'request':request_id},409)
    stock=next(x for x in section('inventory_report','inventory.center_stock') if x['centerId']==center['id'])
    check(stock['onHand']==4 and stock['available']==4,'Incorrect inventory after allocation retry')
    sale_input={'center':center['id'],'book':book['id'],'person':record['id']}
    command('book_sales/quote',{**sale_input,'qty':'5'},409)
    command('book_sales/quote',{**sale_input,'qty':'2'})
    sale=next(x for x in section('book_sales','inventory.sales') if x['centerId']==center['id'])
    command('sales_management/cancel',{'sale':sale['id']})
    check(next(x for x in section('book_sales','inventory.sales') if x['id']==sale['id'])['status']=='cancelled',
          'Pending sale cancellation failed')
    print('PASS: request approval, stock allocation and replay guard, stock limit, quote and cancellation')
    print('PASS: organization stale-edit and deactivate guards, command retry and lookup')

def run():
    p=argparse.ArgumentParser(description=__doc__)
    p.add_argument('--url',default='http://127.0.0.1:5086')
    p.add_argument('--mode',choices=['local','cloud','cloud-container'],default='local')
    p.add_argument('--restart-container',help='Optional isolated local Docker container ID, never a cloud production instance')
    a=p.parse_args(); check(not a.restart_container or a.mode!='cloud','Cloud restart must be done through Liara separately')
    password=os.environ.get('MEHRYAR_TEST_PASSWORD') or getpass.getpass('Operator passphrase: ')
    c=Client(a.url,a.mode); c.ready(); c.call('/health/live',authenticated=False)
    html=c.call('/',authenticated=False); check(isinstance(html,bytes) and b'id="root"' in html,'Production frontend missing')
    c.call('/api/v1/records/people.persons',expected=401,authenticated=False)
    c.call('/api/v1/session/login','POST',{'password':password},expected=403,authenticated=False,mutation_header=False)
    if a.mode.startswith('cloud'):c.call('/api/v1/session/login','POST',{'password':password},expected=403,authenticated=False,origin='https://not-mehryar.invalid')
    c.login(password)
    coverage=json.loads((ROOT/'database/crud-coverage.json').read_text())
    menu=json.loads((ROOT/'src/frontend/mehr-yar-web/src/phase1.ts').read_text().split(' = ',1)[1])
    for table in coverage['tables']:
        data=c.call('/api/v1/records/'+table);check(isinstance(data.get('rows'),list),f'Invalid table response: {table}')
    print('PASS: all 91 database read endpoints')
    for page,spec in menu['pages'].items():
        if spec['mode']=='service':path='/api/v1/phase1/pages/'+page
        elif spec['mode']=='catalog':path='/api/v1/catalog/'+page
        elif spec['mode']=='real':path='/api/v1/'+{'units':'organizational-units','centers':'centers','buildings':'buildings','classrooms':'classrooms'}[page]
        else:continue
        check(isinstance(c.call(path),list),f'Invalid page response: {page}')
    print('PASS: all 39 page data endpoints')
    if a.mode != 'cloud':
        check_disposable_workflows(c)
    root='/api/v1/records/people.persons'; child='/api/v1/records/people.instructor_profiles'; row=None; dependent=None
    values={'FullName':'Acceptance '+uuid.uuid4().hex,'FatherName':None,'Gender':None,'MaritalStatus':None,'IsActive':True}
    try:
        row=c.call(root,'POST',{'values':values},201); key=row['id']; old=row['version']
        stored=c.call(root+'/'+key)
        check(stored['values']['FullName']==values['FullName'] and stored['version']==old,'Create/read version mismatch')
        values['FullName']='Acceptance update '+uuid.uuid4().hex
        row=c.call(root+'/'+key,'PUT',{'values':values,'version':old}); check(row['version']!=old,'Version did not change')
        check(c.call(root+'/'+key)['version']==row['version'],'Update/read version mismatch')
        c.call(root+'/'+key,'PUT',{'values':values,'version':old},409)
        childvalues={f['name']:None for f in coverage['tables']['people.instructor_profiles']['fields'] if f['write']}
        childvalues['PersonId']=str(uuid.uuid4()); c.call(child,'POST',{'values':childvalues},409)
        childvalues['PersonId']=key; dependent=c.call(child,'POST',{'values':childvalues},201)
        c.call(root+'/'+key+'?version='+row['version'],'DELETE',expected=409)
        c.call(child+'/'+dependent['id']+'?version='+dependent['version'],'DELETE',expected=204);dependent=None
        if a.restart_container:
            check(bool(a.restart_container.strip()) and not a.restart_container.startswith('-'),'Invalid container ID')
            subprocess.run(['docker','restart',a.restart_container],check=True,stdout=subprocess.DEVNULL)
            # Docker can assign a different ephemeral host port on restart.
            binding=subprocess.check_output(['docker','port',a.restart_container,'8080/tcp'],text=True).strip()
            host, port=binding.rsplit(':',1)
            check(host=='127.0.0.1' and port.isdigit(),'Expected a loopback test port')
            c=Client('http://'+binding,a.mode)
            c.ready();c.login(password)
            check(c.call(root+'/'+key)['values']['FullName']==values['FullName'],'Record lost after restart')
            print('PASS: persisted record survived application restart')
        c.call(root+'/'+key+'?version='+row['version'],'DELETE',expected=204);row=None
        c.call(root+'/'+key,expected=404)
        print('PASS: CRUD, stale update rejection, orphan rejection, referenced-parent deletion rejection')
        c.call('/api/v1/records/audit.events')
        # Read-only table writes must never succeed.
        c.call('/api/v1/records/audit.events','POST',{'values':{}},(404,405))
        saved=c.cookie;c.call('/api/v1/session/logout','POST',expected=204)
        if a.mode.startswith('cloud'):
            c.cookie=saved;c.call('/api/v1/session',expected=401)
            print('PASS: logged-out cloud cookie cannot be replayed')
        print('PASS: authentication, request protection and selected write guards')
    finally:
        if dependent:
            try:c.call(child+'/'+dependent['id']+'?version='+dependent['version'],'DELETE',expected=204)
            except Exception:print('WARNING: dependent acceptance record cleanup failed')
        if row:
            try:c.call(root+'/'+row['id']+'?version='+row['version'],'DELETE',expected=204)
            except Exception:print('WARNING: acceptance record cleanup failed')

if __name__=='__main__':run()
