import { useEffect, useState, useCallback, useRef, type FormEvent, type ReactNode } from 'react'
import { ApiError, request } from './api'
import { crudManifest } from './crudManifest'
import { phase1 } from './phase1'
import { digit, normalize, businessLabel, businessValue } from './domain'

type Scalar = string | number | boolean | null
type Row = { id: string; version: string; canEdit: boolean; values: Record<string, Scalar> }
type Result = { rows: Row[]; hasMore: boolean }
type Field = { name: string; column: string; kind: string; nullable: boolean; ref: string | null; write: boolean; choices?: readonly string[] }
type Table = { label: string; mode: 'crud'|'read'|'dedicated'; fields: readonly Field[]; guard: { field: string; value: string } | null }
const tables = crudManifest.tables as Record<string, Table>
const pageTables = crudManifest.pages as Record<string, readonly string[]>
const label = (f: Field) => businessLabel(f.name)
const route = (t: string) => `/api/v1/records/${t}`
const message = (e: unknown) => e instanceof Error ? e.message : 'خطای نامشخص'
const labelOf = (r: Row) => String(r.values.Name ?? r.values.FullName ?? r.values.Title ?? r.values.TName ?? r.values.FaName ?? r.values.GpTitle ?? r.values.DictName ?? r.values.Code ?? r.values.Specialty ?? r.values.TerminalCode ?? r.values.Label ?? r.values.SaleNumber ?? r.values.SerialNumber ?? r.values.TextAnswer ?? r.values.Prompt ?? r.values.VersionNumber ?? r.values.Subject ?? 'بدون عنوان')
function localDateTime(value:string){const d=new Date(value);if(Number.isNaN(d.getTime()))return '';return new Date(d.getTime()-d.getTimezoneOffset()*60000).toISOString().slice(0,19)}
function fieldText(v: Scalar | undefined, f?:Field) { return businessValue(v, !!f?.choices||!!f&&['Status','Gender','MaritalStatus','Decision','FormType','DiscountType','PreviousStatus','NewStatus','Outcome','MovementType'].includes(f.name)) }
function useRecordPage(table: string, offset: number, revision: number, onError: (e: unknown) => void) {
  const url = `${route(table)}?offset=${offset}`
  const [response, setResponse] = useState<{url: string; revision: number; data?: Result; error?: string} | null>(null)
  useEffect(() => {
    let active = true
    void request<Result>(url).then(data => {
      if (active) setResponse({url, revision, data})
    }).catch(e => {
      if (active) { setResponse({url, revision, error: message(e)}); onError(e) }
    })
    return () => { active = false }
  }, [url, revision, onError])
  return response?.url === url && response.revision === revision ? response : null
}
function ReferenceValue({field,value,onError,resolve}:{field:Field;value:Scalar|undefined;onError:(e:unknown)=>void;resolve:(ref:string,id:string)=>Promise<string>}) {
  const [result,setResult]=useState<{key:string; text:string}|null>(null);const ref=field.ref;const key=ref+'/'+value
  useEffect(()=>{if(!ref||!value)return;let alive=true;void resolve(ref,String(value)).then(name=>{if(alive)setResult({key,text:name})}).catch(e=>{if(alive){setResult({key,text:'نام در دسترس نیست'});onError(e)}});return()=>{alive=false}},[ref,value,key,onError,resolve]);
  return <>{!value?'—':result?.key===key?result.text:'…'}</>
}
function ForeignField({field,value,onChange,disabled,onError}:{field: Field;value:string;onChange:(v:string)=>void;disabled:boolean;onError:(e:unknown)=>void}) {
  const [offset,setOffset]=useState(0)
  const response=useRecordPage(field.ref!,offset,0,onError)
  const result=response?.data, err=response?.error, loading=response===null
  return <div className="crud-reference"><select required={!field.nullable} disabled={disabled||loading} value={value} onChange={e=>onChange(e.target.value)}><option value="">انتخاب کنید</option>{value&&!result?.rows.some(r=>r.id===value)&&<option value={value}>گزینه انتخاب‌شده</option>}{result?.rows.map(r=><option key={r.id} value={r.id}>{labelOf(r)}</option>)}</select><div className="crud-ref-pages"><button type="button" className="secondary" disabled={disabled||loading||!offset} onClick={()=>setOffset(x=>Math.max(0,x-50))}>قبلی</button><button type="button" className="secondary" disabled={disabled||loading||!result?.hasMore} onClick={()=>setOffset(x=>x+50)}>بعدی</button><small>{loading?'در حال دریافت…':err||(!result?.rows.length?'رکورد مرجع موجود نیست':'')}</small></div></div>
}
function RecordTable({table,onExpired,readOnly=false}:{table:string;onExpired:()=>void;readOnly?:boolean}) {
  const spec=tables[table]; const editable=spec.mode==='crud'&&!readOnly; const fields=spec.fields.filter(f=>f.write)
  const [offset,setOffset]=useState(0),[mutationError,setMutationError]=useState(''),[notice,setNotice]=useState(''),[busy,setBusy]=useState(false),[editor,setEditor]=useState<{row:Row|null;readOnly:boolean}|null>(null),[values,setValues]=useState<Record<string,string>>({}),[filter,setFilter]=useState(''),[formError,setFormError]=useState(''),[reload,setReload]=useState(0)
  const [sort,setSort]=useState<{field:string;asc:boolean}|null>(null)
  const dialogRef=useRef<HTMLDialogElement>(null)
  const [original,setOriginal]=useState('')
  const referenceCache=useRef(new Map<string,Promise<string>>())
  const resolve=useCallback((ref:string,id:string)=>{const key=ref+'/'+id;let result=referenceCache.current.get(key);if(!result){result=request<Row>(`${route(ref)}/${encodeURIComponent(id)}`).then(labelOf).catch(e=>{referenceCache.current.delete(key);throw e});referenceCache.current.set(key,result)}return result},[])
  useEffect(()=>{referenceCache.current.clear()},[reload])
  const dirty=!!editor&&!editor.readOnly&&JSON.stringify(values)!==original
  function closeEditor(){if(!busy&&(!dirty||window.confirm('تغییرات ذخیره نشده است؛ فرم بسته شود؟')))setEditor(null)}
  useEffect(()=>{const d=dialogRef.current;if(!editor||!d)return;const previous=document.activeElement as HTMLElement|null;d.showModal();return()=>{d.close();previous?.focus()}},[editor])
  const handle=useCallback((e:unknown)=>{if(e instanceof ApiError&&e.status===401)onExpired()},[onExpired])
  const response=useRecordPage(table,offset,reload,handle)
  const loading=response===null, error=response?.error??'', rows=response?.data?.rows??[], more=response?.data?.hasMore??false

  useEffect(()=>{if(!dirty)return;const listener=(e:BeforeUnloadEvent)=>{e.preventDefault();e.returnValue=''};window.addEventListener('beforeunload',listener);return()=>window.removeEventListener('beforeunload',listener)},[dirty])
  function open(row:Row|null,readOnly=false) {if(editor&&!editor.readOnly&&!window.confirm('فرم جاری بسته شود؟'))return;setEditor({row,readOnly});const initial=Object.fromEntries(fields.map(f=>[f.name,row ? (row.values[f.name]===null||row.values[f.name]===undefined?'':f.kind==='t'?localDateTime(String(row.values[f.name])):String(row.values[f.name])):f.kind==='b'?'false':'']));setOriginal(JSON.stringify(initial));setValues(initial);setFormError('');setNotice('')}
  async function submit(e:FormEvent) {e.preventDefault();if(!editable||!editor||editor.readOnly||busy)return;setBusy(true);setFormError('');try{const input=Object.fromEntries(fields.map(f=>[f.name,values[f.name]===''&&f.nullable?null:f.kind==='t'&&values[f.name]&&!/Z$|[+-]\d\d:\d\d$/.test(values[f.name])?new Date(values[f.name]).toISOString():['i','m','l'].includes(f.kind)?normalize(values[f.name]):values[f.name]]));await request<Row>(route(table)+(editor.row?`/${editor.row.id}`:''),editor.row?'PUT':'POST',{values:input,version:editor.row?.version});setEditor(null);setNotice('اطلاعات با موفقیت ذخیره شد.');setReload(x=>x+1)}catch(e){handle(e);setFormError(message(e))}finally{setBusy(false)}}
  async function remove(row:Row) {if(!editable||busy||!row.canEdit||!window.confirm('این رکورد برای همیشه حذف شود؟ در صورت وجود وابستگی، حذف رد خواهد شد.'))return;setBusy(true);setMutationError('');setNotice('');try{await request<void>(`${route(table)}/${row.id}?version=${encodeURIComponent(row.version)}`,'DELETE');setNotice('مورد انتخاب‌شده حذف شد.');setReload(x=>x+1)}catch(e){handle(e);setMutationError(message(e))}finally{setBusy(false)}}
  const presentationFields=spec.fields.filter(f=>!['Id','Version','AggregateId','EntityId','ResourceId','ExternalEventId','MessageId','SecretRefId','ActorId'].includes(f.name)&&(!/Id$/.test(f.name)||!!f.ref))
  const displayFields=presentationFields.filter(f=>f.name!=='CreatedAtUtc').slice(0,7)
  const columns=displayFields.length?displayFields:presentationFields.slice(0,2)
  const visible=rows.filter(r=>!filter||presentationFields.some(f=>!f.ref&&normalize(fieldText(r.values[f.name],f)).includes(normalize(filter))))
  if(sort)visible.sort((a,b)=>{const x=a.values[sort.field],y=b.values[sort.field];const c=typeof x==='number'&&typeof y==='number'?x-y:String(x??'').localeCompare(String(y??''),'fa',{numeric:true});return sort.asc?c:-c})
  return <section className="panel crud-panel" data-record-key={table} data-unsaved={dirty?'true':undefined}>
    <div className="crud-heading"><div><div className="crud-title-line"><h2>{spec.label}</h2><span className={`mode-tag ${editable?'editable':'locked'}`}>{editable?'قابل ویرایش':'فقط خواندنی'}</span></div></div><div className="rc4-actions"><button className="secondary" disabled={loading||busy} onClick={()=>{setMutationError('');setReload(x=>x+1)}}><span aria-hidden="true">↻</span> بازخوانی</button>{editable&&<button className="primary" disabled={loading||busy||!!error} onClick={()=>open(null)}><span aria-hidden="true">＋</span> رکورد جدید</button>}</div></div>
    {!editable&&<p className="inline-note">تغییر این سوابق از این بخش امکان‌پذیر نیست.</p>}
    {spec.guard&&<p className="inline-note">ویرایش و حذف فقط در وضعیت اولیه مجاز است.</p>}
    {(error||mutationError)&&<div role="alert" className="error-banner">{error||mutationError}</div>}{notice&&<div role="status" className="rc4-success">{notice}</div>}
    {editor&&<dialog ref={dialogRef} className="crud-dialog" aria-labelledby="crud-dialog-title" onCancel={e=>{e.preventDefault();closeEditor()}}><form className="crud-dialog-form" onSubmit={submit}><header><div><span className="page-kicker">{spec.label}</span><h2 id="crud-dialog-title">{editor.readOnly?'جزئیات رکورد':editor.row?'ویرایش رکورد':'ایجاد رکورد'}</h2></div><button type="button" className="close" aria-label="بستن فرم" onClick={closeEditor} disabled={busy}>×</button></header><div className="crud-dialog-body"><p className="muted">{editor.readOnly?'اطلاعات ثبت‌شده در سامانه':'فیلدهای ستاره‌دار الزامی هستند.'}</p><div className="rc4-form-grid">{(editor.readOnly?presentationFields:fields).map(f=><label key={f.name}><span>{label(f)}{!editor.readOnly&&!f.nullable&&<em> *</em>}</span>{editor.readOnly?<span className="crud-detail">{f.ref?<ReferenceValue field={f} value={editor.row?.values[f.name]} onError={handle} resolve={resolve}/>:fieldText(editor.row?.values[f.name],f)}</span>:f.ref?<ForeignField field={f} value={values[f.name]??''} onChange={v=>setValues(o=>({...o,[f.name]:v}))} disabled={busy||!!editor.row} onError={handle}/>:f.kind==='b'||f.choices?<select required={!f.nullable} value={values[f.name]??''} disabled={busy} onChange={e=>setValues(o=>({...o,[f.name]:e.target.value}))}><option value="">انتخاب کنید</option>{(f.kind==='b'?['true','false']:f.choices!).map(v=><option key={v} value={v}>{businessValue(v,true)}</option>)}</select>:<input required={!f.nullable} disabled={busy} value={values[f.name]??''} maxLength={f.kind.startsWith('s')?Number(f.kind.slice(1)):undefined} type={f.kind==='d'?'date':f.kind==='t'?'datetime-local':'text'} step={f.kind==='t'?1:undefined} inputMode={['i','m','l'].includes(f.kind)?'decimal':undefined} onChange={e=>setValues(o=>({...o,[f.name]:e.target.value}))}/>}</label>)}</div>{formError&&<p role="alert" className="error-banner">{formError}</p>}</div><footer className="crud-dialog-footer">{!editor.readOnly&&<button className="primary" disabled={busy}>{busy?'در حال ثبت…':'ذخیره'}</button>}<button type="button" className="secondary" disabled={busy} onClick={closeEditor}>بستن</button></footer></form></dialog>}
    <div className="crud-toolbar"><label className="crud-search"><span>جست‌وجو در صفحه جاری</span><div className="record-search"><span aria-hidden="true">⌕</span><input value={filter} onChange={e=>setFilter(e.target.value)} placeholder="جست‌وجو در رکوردها…"/>{filter&&<button className="mini" aria-label="پاک کردن فیلتر" onClick={()=>setFilter('')}>×</button>}</div></label><div className="crud-count">{loading||error?'—':digit(visible.length)} <small>رکورد در صفحه جاری</small></div></div>
    {loading?<div role="status" className="crud-loading"><span className="loading-dot"/>در حال دریافت داده‌ها…</div>:!error&&<div className="rc4-table-scroll"><table><thead><tr>{columns.map(f=><th key={f.name} aria-sort={sort?.field===f.name?(sort.asc?'ascending':'descending'):'none'}><button className="sort-header" disabled={!!f.ref} onClick={()=>setSort(old=>({field:f.name,asc:old?.field===f.name?!old.asc:true}))}>{label(f)}<span aria-hidden="true">{f.ref?'':sort?.field===f.name?(sort.asc?'↑':'↓'):'↕'}</span></button></th>)}<th>عملیات</th></tr></thead><tbody>{visible.length?visible.map(r=><tr key={r.id}>{columns.map(f=><td key={f.name}>{typeof r.values[f.name]==='boolean'?<span className={`mode-tag ${r.values[f.name]?'editable':'locked'}`}>{fieldText(r.values[f.name],f)}</span>:f.ref?<ReferenceValue field={f} value={r.values[f.name]} onError={handle} resolve={resolve}/>:fieldText(r.values[f.name],f)}</td>)}<td><div className="row-actions"><button className="mini" disabled={busy} onClick={()=>open(r,true)}>مشاهده</button>{editable&&r.canEdit&&<><button className="mini" disabled={busy} onClick={()=>open(r)}>ویرایش</button><button className="mini danger" disabled={busy||!!editor} onClick={()=>void remove(r)}>حذف</button></>}</div></td></tr>):<tr><td colSpan={columns.length+1}><div className="crud-empty-state"><span aria-hidden="true">▤</span><h3>{filter?'نتیجه‌ای یافت نشد':'هنوز رکوردی وجود ندارد'}</h3><p>{filter?'عبارت جست‌وجو را تغییر دهید.':'اطلاعات ثبت‌شده در این بخش نمایش داده می‌شوند.'}</p>{!filter&&editable&&<button className="secondary" disabled={busy} onClick={()=>open(null)}>ایجاد اولین رکورد</button>}{filter&&<button className="secondary" onClick={()=>setFilter('')}>پاک کردن جست‌وجو</button>}</div></td></tr>}</tbody></table></div>}
    <div className="rc4-pages"><button className="secondary" disabled={!offset||loading||busy||!!editor} onClick={()=>setOffset(x=>Math.max(0,x-50))}>قبلی</button><span>صفحه {digit(offset/50+1)} · {digit(rows.length)} رکورد دریافت‌شده</span><button className="secondary" disabled={!more||loading||busy||!!editor} onClick={()=>setOffset(x=>x+50)}>بعدی</button></div>
  </section>
}
export function RecordTabs({page,defaultRecords,onExpired,children}:{page:string;defaultRecords:boolean;onExpired:()=>void;children:ReactNode}) {
  const names=pageTables[page]??[];const [active,setActive]=useState(defaultRecords&&names.length?'records':'domain'),[table,setTable]=useState(names[0]??'')
  const change=(fn:()=>void)=>{if(!document.querySelector('[data-unsaved="true"]')||window.confirm('تغییرات ذخیره نشده است؛ ادامه می‌دهید؟'))fn()}
  if(!names.length)return <>{children}</>
  const item=phase1.groups.flatMap(g=>g.items).find(i=>i.id===page)
  return <div className="crud-workspace">{active==='records'&&<section className="overview-heading record-page-heading"><div><span className="page-kicker">مدیریت اطلاعات / {phase1.groups.find(g=>g.items.some(i=>i.id===page))?.title}</span><h1>{item?.title??page}</h1></div><span className="table-total">{digit(names.length)} بخش مرتبط</span></section>}<div className="crud-tabs"><button className={active==='domain'?'primary':'secondary'} onClick={()=>change(()=>setActive('domain'))}>عملیات</button><button className={active==='records'?'primary':'secondary'} onClick={()=>change(()=>setActive('records'))}>مدیریت اطلاعات</button></div>{active==='domain'?children:<>{(page==='system_users'||page==='access_levels')&&<p className="inline-note">ثبت این اطلاعات، دسترسی ورود به سامانه ایجاد نمی‌کند.</p>}<div className="crud-selector"><label className="related-select">بخش اطلاعات<select value={table} onChange={e=>{const next=e.target.value;change(()=>setTable(next))}}>{names.map(n=><option key={n} value={n}>{tables[n].label}</option>)}</select></label><div className="related-tables" role="group" aria-label="بخش اطلاعات">{names.map(n=><button key={n} className={n===table?'selected':''} aria-pressed={n===table} onClick={()=>change(()=>setTable(n))}><span aria-hidden="true">{tables[n].mode==='crud'?'▤':'◫'}</span>{tables[n].label}</button>)}</div></div><RecordTable key={table} table={table} onExpired={onExpired} readOnly={page==='sales_report'||page==='inventory_report'}/></>}</div>
}
