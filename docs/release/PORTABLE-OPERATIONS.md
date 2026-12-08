# MehrYar — Portable Docker CRUD edition

**Deployment candidate, not an accepted production release.** Same 39 Persian RTL submenus, 91 relational table definitions, 61 CRUD/archive entity types and 30 protected/read-only/command-managed types. No mock API. Single operator; external workflows and multi-user enterprise authorization are outside this edition. Only authorized non-sensitive presentation data until acceptance is complete.

## Build once, run on a compatible Docker host

Extract the complete ZIP into a **new folder**, not over a previous release. Run Docker commands from the archive root. The root Dockerfile bundles the compiled frontend, verifies its checksum, builds ASP.NET Core, includes EF migrations, and runs as an unprivileged user on port 8080. No external Dockerfile frontend, Node.js, Windows or Liara dependency is required to build the app. It requires Microsoft image registry/NuGet access or trusted equivalents. The PostgreSQL image must also be available on the target host. Linux container mode is required, including on Docker Desktop.

```sh
docker build -t mehryar-crud:portable .
```

To transfer the built image (not the database):

```sh
docker save -o mehryar-image.tar mehryar-crud:portable
# On another compatible Docker host:
docker load -i mehryar-image.tar
```

Alternatively publish the **tested** image to your private OCI registry and use its immutable digest in `MEHRYAR_IMAGE`. Build for the target CPU architecture and test that architecture; no multi-architecture image has been verified here.

## Database credentials on upgrade

The portable stack uses the database owner for migrations and a dedicated login, `mehryar_app`, for the web process. The provisioning job runs after migrations. New environment files include `MEHRYAR_DB_APP_PASSWORD`. For an existing installation, add a fresh random application password to the existing private environment file and preserve its owner password and banking key. Run `docker compose --env-file .env.portable up -d` to apply the grants and recreate the app. A managed PostgreSQL deployment needs equivalent grants from its database administrator. Use a migration credential for the one-off migration job and the application credential for the running service.

## Deploy on a VPS or Docker server

Create a dedicated database and secrets using the Compose stack. Python is only needed for the one-time setup helper; it is not required in the running container. The helper does not overwrite existing secrets. Protect the file with restrictive permissions (on Windows restrict the file ACL to your user/admin). Keep the original database credentials and banking key on every redeploy.

```sh
python3 scripts/create-portable-env.py --domain app.example.com
# Replace app.example.com with your actual DNS name before running.
docker compose --env-file .env.portable up -d
```

The default stack exposes only a loopback host port (5086) for an existing HTTPS reverse proxy. Configure the proxy to forward requests to `http://127.0.0.1:5086`, preserve the original Host header and redirect HTTP to HTTPS. Do not expose the backend port directly. PostgreSQL has no published port, and its volume survives restarts/redeploys. The app waits for the migration job to finish successfully. To use the optional Caddy proxy instead, point public DNS at your host, ensure ports 80/443 are free and reachable, then run:

```sh
docker compose --env-file .env.portable -f compose.yaml -f compose.proxy.yaml up -d
```

Use either your own proxy or the optional Caddy proxy, not both. Optional `POSTGRES_IMAGE` and `CADDY_IMAGE` environment values support trusted alternate registry/digest references. `MEHRYAR_HOST_PORT` changes only the host's loopback port. Optional `MEHRYAR_IMAGE` selects a published app image; if absent the stack uses `mehryar-crud:portable`. Private PostgreSQL network uses `Prefer` TLS mode for non-sensitive presentation use only; for production data use an appropriately secured database with verified TLS, restricted credentials and security acceptance.

## Deploy on Liara or another managed container platform

Use the same image or build using the root Dockerfile; see [README-LIARA.md](../../README-LIARA.md) for Liara's ZIP upload path. Provision separate PostgreSQL 16.x, database `mehryar_crud_cloud` and a dedicated role, private network and TLS-enabled ingress. Configure environment variables from `deployment/portable/runtime.env.example` (never upload real secrets). Existing `LiaraCrud` remains accepted as a compatibility alias/profile; `PortableCrud` is the new default. The HTTPS origin must match the browser's real public origin, on standard port 443. Prefer `VerifyFull` for provider DB TLS. For an external database, run the image once with `--migrate` using the same runtime configuration, or opt in to `Deployment__MigrateOnStart=true` for a single first-start instance after reviewing migrations. Set it back to false after successful deployment. Platforms need not support Compose; they can supply the app, PostgreSQL and ingress separately.

## Verify and operate

- Before first deployment, run `sh scripts/run-acceptance.sh` on a Docker-enabled isolated CI host. It tests a real PostgreSQL database and HTTP API. The included GitHub workflow can build/test and export the accepted image and migration SQL (manual dispatch). No CI run has been initiated.
- Review generated migrations: `docker buildx build --target migration-export --output type=local,dest=./artifacts/migrations .`. Keep these sources and SQL; do not rebuild a changed baseline under the same migration IDs.
- Check `https://YOUR_ACTUAL_HOST/health/ready` returns HTTP 200 with `status: Ready`, `tables: 91`. Check actual login, permitted CRUD, restart persistence, HTTPS and backup/restore before presenting.
- Inspect logs: `docker compose --env-file .env.portable logs --tail 100 app migrate`.
- Stop without losing data: `docker compose --env-file .env.portable stop`. Never use `down -v` on an existing data volume.
- Backup: from a shell on the Compose host, `docker compose --env-file .env.portable exec -T postgres pg_dump -U mehryar -d mehryar_crud_cloud -Fc > mehryar.dump`. In Windows PowerShell 5.1 do not redirect binary dumps with `>`; use `docker compose --env-file .env.portable exec -T postgres pg_dump -U mehryar -d mehryar_crud_cloud -Fc -f /tmp/mehr.dump` then `docker compose --env-file .env.portable cp postgres:/tmp/mehr.dump ./mehryar.dump`. Protect backups and keys; test restore to an isolated database. Provider-managed database backups are configured at the provider.
- Upgrade: backup and test restore, stop app, update `MEHRYAR_IMAGE` to the accepted new digest, run migration job explicitly with `docker compose --env-file .env.portable run --rm migrate`, then recreate the app. Never reuse generated baseline migration IDs for different SQL. Rollback may require restoring the matching database backup, not merely reverting the image.

## Local compatibility

`Accept-MehrYar.ps1` / `.bat` are the current Windows acceptance entry points; `compose.crud.yaml` is the isolated local acceptance stack. Neither is necessary for hosted deployment. Their database name and volume differ from the hosted edition. Legacy RC5 development Compose file is now `compose.development.yaml`. Do not reuse earlier database names or volumes automatically.

## Validation boundaries

See `docs/release/PORTABLE-DELIVERY-VERIFICATION.md`. This environment lacks Docker, .NET and PostgreSQL. The source checks, frontend checksum and configuration syntax are tested, but image build, database migration, live CRUD, HTTPS and hosting acceptance are unverified. The image is **not prebuilt** in the ZIP. Existing single-operator security, ephemeral cookie keys (sessions require login after restart), fixed database name and migration role ownership are deliberate current constraints. Use one app replica only. No official enterprise release, hosting deployment or account action has been performed.
