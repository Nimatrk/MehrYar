# MehrYar | Liara deployment adapter

The root [README.md](README.md) describes the platform-neutral container package. The same Docker image works here; `LiaraCrud` remains a compatibility setting.

**Deferred: do not deploy until the Windows acceptance tests pass, manual acceptance is complete and the owner approves v1.0.0.**

The archive contains the full React/TypeScript and ASP.NET Core source, a compiled production-mode frontend, PostgreSQL EF Core models, guarded real API endpoints, Dockerfile, fixed migration generation and verification scripts. It has no mock API or sample business records. All 39 submenus remain, 91 tables have mapped read endpoints, 61 entity types have CRUD/archive code and 30 are read-only or command-managed. This is a single-operator presentation environment, not the full multi-user enterprise v1.0.0 release. Use approved non-sensitive presentation records only.

## 1. In Liara Console
- Create a **Docker** application, port **8080**, one instance. A reasonable initial plan is 2 vCPU/2–4 GB RAM; not a measured requirement. Create managed PostgreSQL 16.x (choose the maintained version available in your region) on the same private network. Disable public database access.
- Create a fresh database named `mehryar_crud_cloud` (e.g. `CREATE DATABASE mehryar_crud_cloud;` while connected to `postgres` with a role that can create databases). Prefer a dedicated non-superuser owner for this database and use that role's private credentials. Do not reuse earlier RC databases. The app deliberately refuses other database names. Liara's database management/connection screen provides the host and port; these are account-specific.
- Enable HTTPS and force HTTP to HTTPS at Liara's edge. The application requires its original public Host header. Prefer private ingress or IP restrictions if available.

## 2. Configure runtime settings
Open `deployment/liara/Liara-Setup.html` locally in Chrome or Edge (not the deployed website). Fill in the real HTTPS origin, private DB host/port/user/password and a new operator passphrase. The helper computes the Identity V3 password hash and a random banking key locally. It makes no network requests and stores nothing. Copy each generated key/value into Liara's app environment settings. Do not upload the output. Preserve the banking key securely for future deploys. If replacing an earlier deployment, retain the previous key. The helper leaves migrations off by default; enable only for a fresh database after reviewing migration SQL and passing isolated acceptance.

`Deployment__DatabaseSslMode=VerifyFull` requires a trusted provider certificate and matching private hostname. `Prefer` is acceptable only for a dedicated private, non-sensitive presentation environment; it does not guarantee validated TLS. Do not disable validation to bypass certificate failures. The previous complete `ConnectionStrings__Organization` input remains supported; omit it when using the separate settings from the helper to avoid ambiguity.

## 3. Upload and launch
In the Docker app select **New deployment → Drag & Drop**, upload the supplied ZIP as-is, set port **8080** and root `Dockerfile` if prompted. Do not upload a Compose project or environment secret file. The Dockerfile uses the included compiled frontend assets, checks their SHA-256 manifest, builds and publishes .NET 11, and includes the generated migrations in the runtime image. Node/npm is not needed in the cloud build. The build still requires access to the Microsoft image registry and NuGet; select a build location with access if Liara offers that choice.

Before first launch: run `sh scripts/run-acceptance.sh` on a Docker-enabled isolated CI host (or the included GitHub Actions workflow). Export and review migration SQL with `docker buildx build --target migration-export --output type=local,dest=./artifacts/migrations .`. Keep the accepted generated sources/SQL with this release. For the fresh database set `Deployment__MigrateOnStart=true`; the entrypoint runs the three migrations in order under an advisory lock, verifies physical table/column/constraint expectations and selected rollback-only integrity tests. It stops on failure. After successful first start, set the flag back to `false` and verify redeployment. Never reset history or delete records to bypass a failure. Never regenerate an already applied baseline with changed SQL under the same migration ID.

## 4. Verify before showing your boss
- `https://YOUR_ACTUAL_APP_HOST/health/ready` must return HTTP 200 and `{"status":"Ready","edition":"CRUD","tables":91}`.
- Open the actual HTTPS app, log in with the operator passphrase and verify create/edit/delete of permitted records and persistence after an app restart. Run `python scripts/verify-http.py --url https://YOUR_ACTUAL_APP_HOST --mode cloud` only on a fresh isolated test database. It tests actual HTTP reads for 91 entity and 39 page endpoints, selected relational CRUD, conflict and FK protection, and session revocation. Test HTTPS redirection and backup/restore separately. Do not give others access before the runtime and security gates pass.

## CLI alternative
If the Liara CLI is already authenticated, extract the package and run from its root: `liara deploy --app YOUR_APP_ID --platform docker --port 8080`. Runtime settings and managed database must already exist. No credentials in the command line.

## Verification boundaries
TypeScript, portable asset generation, static API mappings and archive integrity were tested locally. The portable build is not Vite's optimized output. .NET/Docker/PostgreSQL are absent in the authoring environment and registry DNS failed. C# compilation, migrations, live CRUD, HTTPS and Liara startup remain unverified. No Liara account action or purchase has been performed. See `docs/release/LIARA-UPLOAD-VERIFICATION.md` for current evidence.

Official Liara documentation: https://github.com/liara-cloud/docs/blob/master/src/pages/paas/docker/how-tos/deploy-app.mdx and https://github.com/liara-cloud/docs/blob/master/src/pages/dbaas/postgresql/quick-setup.mdx.
