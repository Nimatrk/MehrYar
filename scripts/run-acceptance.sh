#!/bin/sh
# Uses disposable DB volumes and real HTTP requests; no mock server.
set -eu
cd "$(dirname "$0")/.."
command -v docker >/dev/null
case "$#" in
  0) MEHRYAR_IMAGE=mehryar-crud:local ;;
  2) test "$1" = --image || { echo "Usage: $0 [--image IMAGE]" >&2; exit 2; }
     MEHRYAR_IMAGE=$2
     docker image inspect "$MEHRYAR_IMAGE" >/dev/null ;;
  *) echo "Usage: $0 [--image IMAGE]" >&2; exit 2 ;;
esac
export MEHRYAR_IMAGE
# Docker assigns loopback ports so concurrent test projects cannot target each other.
export MEHRYAR_LOCAL_PORT=0 MEHRYAR_CLOUD_PORT=0
umask 077
secret_dir=$(mktemp -d)
project="mehraccept-$(date +%s)-$$"
cleanup() {
  docker compose -p "$project-local" --env-file "$secret_dir/env" -f compose.crud.yaml down -v >/dev/null 2>&1 || true
  docker compose -p "$project-cloud" --env-file "$secret_dir/env" -f compose.cloud-test.yaml down -v >/dev/null 2>&1 || true
  rm -rf "$secret_dir"
}
trap cleanup EXIT HUP INT TERM
python3 - "$secret_dir" <<'PY'
import importlib.util, pathlib, secrets, sys
p=pathlib.Path(sys.argv[1]); spec=importlib.util.spec_from_file_location('secrets_tool','scripts/create-cloud-secrets.py'); mod=importlib.util.module_from_spec(spec);spec.loader.exec_module(mod)
password=secrets.token_urlsafe(32)
(p/'password').write_text(password)
(p/'env').write_text('POSTGRES_PASSWORD='+secrets.token_hex(32)+'\nMEHRYAR_DB_APP_PASSWORD='+secrets.token_hex(32)+'\nBOOTSTRAP_HASH='+mod.identity_hash(password)+'\nBANKING_KEY='+mod.make_key()+'\n')
PY
export MEHRYAR_TEST_PASSWORD=$(cat "$secret_dir/password")
python3 scripts/verify-source.py
python3 scripts/verify-crud-source.py
python3 scripts/verify-portable.py
if [ "$#" -eq 0 ]; then docker build -t "$MEHRYAR_IMAGE" .; fi
for mode in local cloud; do
  if [ "$mode" = local ]; then file=compose.crud.yaml; db=mehryar_crud_release; sql=database/verify-crud-schema.sql; testmode=local
  else file=compose.cloud-test.yaml; db=mehryar_crud_cloud; sql=deployment/liara/verify-schema.sql; testmode=cloud-container; fi
  docker compose -p "$project-$mode" --env-file "$secret_dir/env" -f "$file" up --no-build -d
  docker compose -p "$project-$mode" --env-file "$secret_dir/env" -f "$file" exec -T postgres psql -U mehryar -d "$db" -v ON_ERROR_STOP=1 < "$sql"
  container=$(docker compose -p "$project-$mode" --env-file "$secret_dir/env" -f "$file" ps -q app)
  test -n "$container"
  binding=$(docker compose -p "$project-$mode" --env-file "$secret_dir/env" -f "$file" port app 8080)
  case "$binding" in 127.0.0.1:*) ;; *) echo "Expected a loopback test binding" >&2; exit 1 ;; esac
  python3 scripts/verify-http.py --url "http://$binding" --mode "$testmode" --restart-container "$container"
  # Reapply the same migration artifact to verify idempotence; not a new migration build.
  docker compose -p "$project-$mode" --env-file "$secret_dir/env" -f "$file" run --rm migrate
  docker compose -p "$project-$mode" --env-file "$secret_dir/env" -f "$file" down -v
 done
printf '%s\n' 'PASS: tested image, migration, schema, local and cloud-profile CRUD smoke checks. Liara TLS remains a separate live gate.'
