#!/usr/bin/env python3
"""Create Compose settings without putting secrets in the image or command line."""
import argparse, getpass, importlib.util, os, re, secrets
from pathlib import Path
spec = importlib.util.spec_from_file_location("cloud_secrets", Path(__file__).with_name("create-cloud-secrets.py"))
module = importlib.util.module_from_spec(spec)
spec.loader.exec_module(module)
identity_hash, make_key = module.identity_hash, module.make_key

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--domain', required=True, help='Public DNS hostname, no scheme or port')
    parser.add_argument('--output', type=Path, default=Path('.env.portable'))
    args = parser.parse_args()
    domain = args.domain.lower()
    if len(domain) > 253 or not re.fullmatch(r'(?:[a-z0-9](?:[a-z0-9-]{0,61}[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]{0,61}[a-z0-9])?', domain):
        parser.error('Supply a valid DNS hostname, e.g. app.example.com')
    password = getpass.getpass('Choose operator passphrase (20–128 characters): ')
    if not 20 <= len(password) <= 128 or password != getpass.getpass('Repeat passphrase: '):
        raise SystemExit('Passphrase must match and be 20–128 characters.')
    values = {'MEHRYAR_DOMAIN':domain, 'MEHRYAR_ORIGIN':'https://'+domain, 'MEHRYAR_DB_APP_PASSWORD':secrets.token_hex(32), 'POSTGRES_PASSWORD':secrets.token_hex(32), 'BOOTSTRAP_HASH':identity_hash(password), 'BANKING_KEY':make_key()}
    # Refuse to overwrite secrets on upgrade. On Windows protect file with ACLs.
    fd=os.open(args.output, os.O_CREAT|os.O_EXCL|os.O_WRONLY, 0o600)
    with os.fdopen(fd,'w',encoding='utf-8',newline='\n') as f:
        f.writelines(f'{key}={value}\n' for key,value in values.items())
    print(f'Created {args.output}. Keep it private and backed up. Do not regenerate on upgrade.')
if __name__ == '__main__': main()
