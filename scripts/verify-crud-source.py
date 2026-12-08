"""Static source coverage checks; not a substitute for C# or PostgreSQL execution."""
import json, re, pathlib
r=pathlib.Path(__file__).resolve().parents[1]
root=r/'src/backend/MehrYar.Api'
manifest=json.loads((r/'database/crud-coverage.json').read_text())
schema=json.loads((r/'database/phase1-schema.json').read_text())
expected=set(schema['external'])|set(schema['new_tables'])|{'audit.events'}
assert set(manifest['tables'])==expected and len(expected)==91
assert set(sum(manifest['pages'].values(),[]))==set(schema['new_tables'])|{'audit.events'}
assert len(manifest['pages'])==28
classes={}
for f in root.rglob('*.cs'):
    source=f.read_text()
    for match in re.finditer(r'public sealed class (\w+)(?=\s|\{|\()',source):
        tail=source[match.end():]; body=tail[tail.find('{')+1:]; end=re.search(r'^}',body,re.M); body=body[:end.start()] if end else body
        classes[match.group(1)]=set(re.findall(r'public\s+[\w\[\]?<>]+\s+(\w+)\s*\{\s*get;',body))
reg=(root/'Modules/Crud/CrudRegistry.g.cs').read_text()
seen=set()
for line in reg.splitlines():
    m=re.search(r'Map<(\w+), (\w+)>\(app, "([^"]+)", new string\[\] \{(.*?)\}, new string\[\] \{(.*?)\}',line)
    if not m: continue
    typ,context,table,read,write=m.groups(); read=set(re.findall(r'"(\w+)"',read)); write=set(re.findall(r'"(\w+)"',write))
    assert table not in seen; seen.add(table)
    assert read<=classes[typ],(table,read-classes[typ]); assert write<=read
    spec=manifest['tables'][table]
    assert read=={f['name'] for f in spec['fields']};assert write=={f['name'] for f in spec['fields'] if f['write']}
    assert bool(write)==(spec['mode']=='crud')
    assert not any('Ciphertext' in x or 'Digest' in x or x in {'Payload','SecretLocator','TokenDigest','SessionDigest'} for x in read)
    for f in spec['fields']:
        assert not f['ref'] or f['ref'] in expected
assert seen==expected
front=(r/'src/frontend/mehr-yar-web/src/crudManifest.ts').read_text()
assert json.loads(front.split(' = ',1)[1])==manifest
assert 'CrudRegistry.Register(app)' in (root/'Program.cs').read_text()
print('PASS: 91 typed entity route registrations; all 77 added/audit tables associated with original pages; registry/manifest/CLR fields consistent; secret fields excluded.')
print('Coverage:',{mode:sum(v['mode']==mode for v in manifest['tables'].values()) for mode in ['crud','dedicated','read']})
