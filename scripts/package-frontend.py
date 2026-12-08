"""Package the Vite release build, including dependency licenses and checksums."""
from pathlib import Path
import hashlib
import shutil
import subprocess

root = Path(__file__).resolve().parents[1]
web = root / 'src/frontend/mehr-yar-web'
subprocess.run(['npm', 'run', 'build'], cwd=web, check=True)
bundle = web / 'dist'
licenses = bundle / 'licenses'
licenses.mkdir(exist_ok=True)
for package in ('react', 'react-dom', 'scheduler'):
    shutil.copyfile(web / 'node_modules' / package / 'LICENSE', licenses / (package + '.txt'))
target = root / 'deployment/frontend'
if target.exists():
    shutil.rmtree(target)
shutil.copytree(bundle, target)
manifest = ''.join(f'{hashlib.sha256(p.read_bytes()).hexdigest()}  {p.relative_to(target).as_posix()}\n'
                   for p in sorted(target.rglob('*')) if p.is_file())
(root / 'deployment/frontend.sha256').write_bytes(manifest.encode('utf-8'))
