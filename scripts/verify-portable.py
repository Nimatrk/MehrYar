#!/usr/bin/env python3
"""Check build-context completeness and portable deployment invariants (no Docker runtime)."""
from pathlib import Path
import hashlib, json, re
r=Path(__file__).resolve().parents[1]
docker=(r/'Dockerfile').read_text()
program=(r/'src/backend/MehrYar.Api/Program.cs').read_text()
conn=(r/'src/backend/MehrYar.Api/Modules/ReleaseDesignFactories.cs').read_text()
entry=(r/'deployment/liara/start.sh').read_text()
compose=(r/'compose.yaml').read_text()
assert not re.search(r'^\s*#\s*syntax=',docker,re.M)
assert 'Deployment__Profile=PortableCrud' in docker
assert 'USER 1654:1654' in docker and 'EXPOSE 8080' in docker
assert 'COPY --from=publish /image/ /' in docker
for name in ['ReleaseAudit', 'InitialCatalog', 'InitialPhase1Data']:
    assert len(list((r/'src/backend').rglob(f'*_{name}.cs'))) == 1
for line in docker.splitlines():
    if line.startswith('COPY ') and not line.startswith('COPY --from='):
        for path in line.split()[1:-1]:
            assert (r/path).exists(),f'Missing build source {path}'
manifest=r/'deployment/frontend.sha256'
listed=set()
for line in manifest.read_text().splitlines():
    digest,name=line.split('  ',1); p=r/'deployment/frontend'/name
    assert p.is_file() and hashlib.sha256(p.read_bytes()).hexdigest()==digest, name
    listed.add(p.resolve())
assert listed=={p.resolve() for p in (r/'deployment/frontend').rglob('*') if p.is_file()}
assert 'var cloudCrud = profile is "LiaraCrud" or "PortableCrud";' in program
assert 'profile == "Liara" && !args.Contains("--check-model") && !args.Contains("--migrate")' in program
assert 'CookieSecurePolicy.Always' in program and 'o.ListenAnyIP(containerPort)' in program
assert '"PortableCrud"' in conn and 'mehryar_crud_cloud' in conn
assert 'PortableCrud|LiaraCrud)' in entry
assert 'Deployment__Profile: PortableCrud' in compose and 'service_completed_successfully' in compose
assert '127.0.0.1:${MEHRYAR_HOST_PORT:-5086}:8080' in compose
assert 'pgdata:/var/lib/postgresql/data' in compose and 'internal: true' in compose
assert 'ports:' not in compose.split('  postgres:\n    image:',1)[1].split('  migrate:',1)[0]
assert 'Deployment__MigrateOnStart: \'false\'' in compose
assert json.loads((r/'liara.json').read_text())['port']==8080
print(f'PASS: all Docker COPY inputs exist; {len(listed)} frontend files verified; portable/legacy profile wiring, migration gate, persistence, unprivileged user, loopback ingress and private database checks.')
