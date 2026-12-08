# MehrYar — Local CRUD candidate

This package implements the narrowed scope requested after RC5: relational record administration with the existing Persian RTL interface. It is not the final public release, and no external payment, LMS, SMS, or production identity provider is required for basic record maintenance.

## Run (Windows)

Extract the package, start Docker Desktop (Linux containers), and double-click `Start-MehrYar.bat`. First startup builds the real ASP.NET Core and React images, asks you to choose a local administrator password, provisions a fresh persistent PostgreSQL 16.3 database (`mehryar_crud`), applies the three EF Core migration sets, checks the physical schema and opens `http://127.0.0.1:5086/`. Internet access for Docker base images, npm and NuGet is required on the initial build. Windows PowerShell script execution must be allowed by your local policy. No data from older RC databases is migrated or overwritten. If the launcher stops, the console logs are the failure evidence, not a passed acceptance check.

The local app is bound on the host to loopback. Keep `.env.crud` private and backed up with your database because it includes the banking encryption key. The launcher does not send the password to a build argument or store it in plaintext; the password hash and database/key secrets are stored locally. Docker must be running; the launcher does not install Docker. Do not expose this profile on a public server or use real personal or financial information.

## Scope and limits

- 39 original navigation entries and nine groups; 91 table models preserved, with typed read endpoints for every mapped table (some return intentionally restricted projections).
- 47 new entity types have create, read, update and delete routes under explicit field and state guards. The 14 original organization/catalog entities retain their dedicated CRUD/archive routes, including newly implemented local classroom edit/deactivation. Locked records and active references remain protected. A classroom OTP requirement is intentionally deferred in this local-only scope; it is not a production security implementation.
- 30 tables remain read-only through the generic record interface. Some have existing explicit business commands. In particular bank accounts still use their dedicated encrypted registration command; arbitrary changes to payment evidence, posted inventory, security history, credentials, audit rows and integration machinery are not supported. Other business types in this group remain partial. See `database/CRUD-COVERAGE.md` for exact table-level status. This is not universal CRUD for all 91 tables.
- No frontend fixture, fake success, or replacement database is included. The new React record workspace calls the authenticated API; a reported save is only displayed after a successful HTTP response. Existing specialized forms and reports remain accessible under عملیات. Record maintenance is accessible under مدیریت اطلاعات.
- All migrations are generated at build time and applied by the migration container. No generated migration or physical DB execution was possible in the authoring environment. C# compilation, optimized build, real HTTP CRUD, database startup, and container launch remain unverified. `scripts/Test-CrudRuntime.ps1` provides a real CRUD smoke test for the persons table, including stale version conflict and deletion. This does not certify the other tables.
- Public Liara startup remains blocked and Liara deployment is after the approved official release.

## Stop / restart

`docker compose --env-file .env.crud -f compose.crud.yaml stop` stops services without deleting the database volume. Run the launcher again to restart. Do not use `down -v` unless you intend to delete all local records. The package does not include real production data.

## Static verification

Run `python scripts/verify-crud-source.py` and `python scripts/verify-source.py` to reproduce static source checks. Those checks do not compile C# or connect to a DB. The generated registry, frontend manifest and coverage JSON are produced by `python scripts/generate-crud.py`. Historical RC documentation is retained for reference; the above local startup is the entry point for this candidate.

## End-user interface polish
Developer notes and technical names are kept in engineering documentation only. Local synthetic-data warning remains on the login screen. Read-only and unavailable actions remain identified. See `docs/release/UI-RELEASE-AUDIT.md`.
