# RC5 Liara deployment preparation — evidence and limits

## Scope

This change prepares the existing RC5 source for the future approved Liara v1.0.0 deployment. It does not change RC5 into a production release and does not remove its public-startup security gate.

## Source changes

1. Fixed a C# call/signature mismatch: `Program.cs` called `ReleaseConnection.Validate` with deployment profile, expected host and expected user, but the original RC5 helper only accepted one parameter. The helper now supports the explicit Local and Liara validation paths.
2. Added a Liara connection guard requiring an explicit expected private host/user, database `mehryar_phase1`, valid port and non-empty password. Local RC5 target restrictions remain unchanged.
3. Added configurable cloud Kestrel binding to `PORT`/`ASPNETCORE_HTTP_PORTS` (default 8080); local profile remains bound to loopback port 5085.
4. Forced Secure cookies and HSTS in Liara profile.
5. Corrected the Docker build graph so the publish stage inherits the migration-generation stage. Previously generated EF migration source files were not in the publish stage's filesystem.
6. Added a separate BuildKit `migration-export` target for review-only idempotent SQL and SHA256 hashes.
7. Aligned local PostgreSQL Compose image to 16.3, the newest version in Liara's currently published version list, rather than PostgreSQL 17 which is not listed.
8. Added Liara Docker app/database topology and release-gate documentation.

## Static checks performed

- `python scripts/verify-source.py`: PASS (39 menu IDs, 9 groups, 25 returning GET views, 38 command contracts, 91 table definitions).
- `python scripts/verify-liara-prep.py`: PASS (Liara profile gate, DB target guard, port consistency, migration-stage inheritance, placeholder-only secrets, Liara topology documentation).
- `sh -n deployment/liara/prepare-migrations.sh`: PASS.
- Python syntax compilation for source verification scripts: PASS.
- `liara.json.example` JSON parse: PASS.

## Not run / not passed

- .NET SDK is absent in this authoring container; C# Release build and EF model/migration generation were not run.
- Docker is absent; Dockerfile build and runtime image test were not run.
- PostgreSQL/psql are absent; schema migrations and physical schema verification were not run.
- Node dependencies are incomplete in the recovered Linux workspace and outbound DNS is unavailable; npm clean install and production bundle were not run.
- No Liara account credentials, app ID, private network, managed database, or deployment authorization were provided; no Liara resources were created and nothing was deployed.

## Security decision

`Program.cs` still rejects ordinary `Deployment__Profile=Liara` startup. RC5 uses one bootstrap administrator identity and does not yet provide the approved full identity and resource-scoped authorization model. The guard must remain until RC6–RC9 acceptance and explicit v1.0.0 approval. A Docker image that builds is not evidence that the app is safe or ready to publish.
