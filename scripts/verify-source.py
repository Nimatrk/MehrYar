import json,re,pathlib,hashlib
r=pathlib.Path(__file__).resolve().parents[1]; w=r/'src/frontend/mehr-yar-web/src'; p=r/'src/backend/MehrYar.Api/Modules/Phase1Data'; src=json.loads((r/'docs/release/source-menu-inventory.json').read_text()); ui=json.loads((w/'phase1.ts').read_text().split(' = ',1)[1]); inv=json.loads((r/'docs/release/RC4-action-inventory.json').read_text()); c=(p/'Phase1Operations.cs').read_text(); cs=(p/'Phase1Entities.g.cs').read_text();
orig=[x['id'] for g in src['groups'] for x in g['items']]; current=[x['id'] for g in ui['groups'] for x in g['items']]; assert orig==current and len(current)==39 and len(ui['groups'])==9
service={x for x,v in ui['pages'].items() if v['mode']=='service'}; assert len(service)==25 and service==set(inv['views']); assert set(re.findall(r'case "([^/"\n]+)":',c))==service
commands={page+'/'+a['key']:a for page,v in inv['commands'].items() for a in v}; assert set(re.findall(r'case "([^"\n]+/[^"\n]+)":',c))==set(commands)
# Contract validation: each command's parser field name must exactly match UI metadata.
for key,a in commands.items():
 start=c.index('case "'+key+'":'); end=c.find('case "',start+6); code=c[start:end if end>=0 else c.index('default: return Results.NotFound();',start)]; parsed=set(re.findall(r'a\.(?:Text|Guid|Choice|Int|Decimal|Date|Time|OptionalTime)\("([^"\n]+)"',code)); expected={f['name'] for f in a['fields']}; assert parsed==expected,(key,parsed,expected)
 for f in a['fields']:
  if f['type']=='ref':assert re.search(r'"'+re.escape(f['lookup'])+r'"\s*=>',c),(key,f)
assert 'app.MapPhase1Operations()' in (r/'src/backend/MehrYar.Api/Program.cs').read_text()
# Check entity/initializer property references against generated entities. Not a C# compiler.
props={n:set(re.findall(r'public\s+[\w\[\]?<>]+\s+(\w+)\s*\{\s*get;',body)) for n,body in re.findall(r'public sealed class (\w+)\s*\{(.*?)\n\}',cs,re.S)}
for m in re.finditer(r'new\s+(\w+)\s*\{([^{}]*)\}',c):
 name,body=m.groups()
 if name in props:
  # assignment property names (not lambda expressions or strings)
  for prop in re.findall(r'(?:^|,)\s*(\w+)\s*=(?!=|>)',body): assert prop in props[name],(name,prop)
schema=json.loads((r/'database/phase1-schema.json').read_text()); assert len(schema['new_tables'])==76 and len(schema['external'])==14
# Validate generated schema expectations and counts, not a database execution.
sql=(r/'database/verify-schema.sql').read_text()
assert sql.count('Missing UUID primary key')==91
assert sql.count('Missing or incompatible column')==sum(len(t['columns']) for t in schema['new_tables'].values())==556
assert sql.count('Missing expected index')==sum(len(t['unique'])+len(t['indexes']) for t in schema['new_tables'].values())==98
assert sql.count('Missing or invalid FK')==153 and sql.count('Missing check')==93
assert "current_database() <> 'mehryar_rc5'" in sql and sql.rstrip().endswith('ROLLBACK;')
assert 'CatalogCenterReference' in (r/'src/backend/MehrYar.Api/Modules/Catalog/CatalogDbContext.cs').read_text()
assert 'mehryar_rc5' in (r/'src/backend/MehrYar.Api/Modules/ReleaseDesignFactories.cs').read_text()
assert '55437' in (r/'compose.development.yaml').read_text() and '5085' in (r/'src/frontend/mehr-yar-web/vite.config.ts').read_text()
assert 'window.fetch=' not in '\n'.join(f.read_text() for f in w.glob('*.ts*'))
print('PASS: exact 39 menu IDs and ordering, 9 groups; 25 returning GET views; '+str(len(commands))+' UI/command contracts across '+str(len(inv['commands']))+' pages; all reference lookups; 91 table definitions present; no fixture fetch override in release source.')
