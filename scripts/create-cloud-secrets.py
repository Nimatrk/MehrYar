#!/usr/bin/env python3
"""Generate private cloud configuration; never put the password or keys in a source archive."""
import argparse, base64, getpass, hashlib, os, secrets, struct
from pathlib import Path

def identity_hash(password: str) -> str:
    salt = secrets.token_bytes(16)
    derived = hashlib.pbkdf2_hmac('sha512', password.encode('utf-8'), salt, 600_000, dklen=32)
    return base64.b64encode(b'\x01' + struct.pack('>III', 2, 600_000, len(salt)) + salt + derived).decode('ascii')

def make_key() -> str:
    return base64.b64encode(secrets.token_bytes(32)).decode('ascii')

def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('--output', type=Path, default=Path('.env.cloud-secrets'))
    args = p.parse_args()
    password = getpass.getpass('Choose a unique operator passphrase (20–128 characters): ')
    if len(password) < 20 or len(password) > 128 or password != getpass.getpass('Repeat passphrase: '):
        raise SystemExit('Passphrase must match and be 20–128 characters.')
    data = f'Cloud__PasswordHash={identity_hash(password)}\nBanking__MasterKey={make_key()}\n'
    # Exclusive create prevents accidental banking-key replacement.
    fd = os.open(args.output, os.O_WRONLY | os.O_CREAT | os.O_EXCL, 0o600)
    with os.fdopen(fd, 'w', encoding='utf-8') as f: f.write(data)
    print(f'Created {args.output}. Copy values into Liara secret settings; keep this file private and backed up. Do not upload it.')

if __name__ == '__main__': main()
