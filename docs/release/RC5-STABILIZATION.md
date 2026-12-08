# RC5 stabilization — engineering evidence

## Scope
This is a new isolated candidate derived from RC4, not a deployment. All 39 submenus, 9 groups, 25 returning service views, 38 explicit commands and 91 mapped business/audit table definitions are retained. The generated Phase1 model and operation handler source are byte-for-byte unchanged. No provider, identity, or advanced business feature is asserted complete by this candidate.

## Changes and rationale
1. Database isolation: RC5 uses local PostgreSQL at 127.0.0.1:55437, database mehryar_rc5, user mehryar. Runtime and EF design-time factories share an exact target guard; application listens on loopback 5085 and uses its own cookie name. A separately named compose project and volume prevent accidental writes to prior candidates. This is a local testing guard, not a security boundary or production least-privilege design.
2. Mapping fix: the catalog context previously mapped the entire organization Center class while only explicitly mapping two columns. Convention mapping could expect nonexistent PascalCase columns. Replaced with a key-only CatalogCenterReference, excluded from migration ownership. The FK still targets organization.centers.id. Organization owns the actual table.
3. Migration preparation: build and EF tooling consistently use Release configuration; migration detection looks for named files, then checks all three snapshots and mapped table count. Scripts are generated for manual review and hashed; no automatic migration in preparation or regular startup. The explicit migration path refuses an unreachable database, unknown migration history, or model drift. Migration contexts apply sequentially; failure can leave earlier contexts committed, so inspect histories before retrying. No destructive reset is included.
4. Runtime readiness: model/migration consistency, full distinct mapped table count, equality of compiled and applied migration IDs, live PostgreSQL connectivity and mapped column existence. Startup fails closed if any check fails or the frontend bundle is absent. Health endpoint returns 503 on failed readiness. Full column type/constraint checks are separate SQL verification, not part of ordinary startup.
5. Expanded physical verifier: 91 table names and UUID PKs, 556 columns (types and nullability) in the 76 new-model tables, 98 explicit index/key expectations (82 unique keys and 16 query indexes), 153 new FK definitions and 93 new check names. Verifier checks FK columns, targets and restrictive delete behavior, and selected positive/negative smoke tests under rollback. It does not compare the semantic expression of every check constraint, every inherited column/index, or all possible business invariants. EF convention-generated indexes are not exhaustively checked. SQL fixtures use learner form type matching RC4 service vocabulary.
6. Preflight and smoke tests: added developer environment probe and physical SQL test wrapper; existing API tests now require RC5 readiness before writing synthetic records. Older setup documents marked historical. No default secrets, fixture writes or frontend fetch overrides added.

## Verification actually performed in this execution environment
- Python deterministic generator: PASS (76 new tables, 153 new FK definitions, 93 checks); output hashes stable across rerun for five artifacts.
- Static route/command/model contract inventory (`python scripts/verify-source.py`): PASS, 39 IDs in order, 9 groups, 25 returning GET views, 38 command contracts and reference lookups. Generated SQL expectation counts matched. Static checks do not compile C# or execute SQL.
- RC4 comparison: PASS, Phase1 model JSON, generated entities and mappings, service handler and frontend menu definitions byte-identical.
- TypeScript app and Node config checks: PASS (using recovered archived dependencies; no fresh npm install).
- Production bundle: BLOCKED. `npm run build` exited 127 because recovered Vite shim was not executable on Linux; invoking Vite directly exited 1 because `@rolldown/binding-linux-x64-gnu` is absent (archive contains Windows binding only). Preserve lockfiles; restore packages on a supported developer machine.
- .NET, PostgreSQL, Docker, PowerShell: not installed here. NuGet DNS resolution failed. No C# compilation, migration generation, PowerShell script execution, actual PostgreSQL tests, backend startup or live end-to-end testing was possible.

## Exit criteria for RC5 (not yet passed)
1. Developer preflight and locked restore pass on actual Windows machine.
2. Release backend build and frontend production bundle pass.
3. All migration snapshots match, generated SQL reviewed, fresh RC5 DB migrated in order.
4. Physical schema verification passes on real PostgreSQL, including negative smoke tests.
5. RC5 ready endpoint returns 200, 39 read routes work, selected write/negative/replay checks and persistence across restart pass. Verify audit, then exercise DB loss/recovery; report exact test outputs.

## Remaining beyond RC5
RC4 business gaps remain: secure identity and permission enforcement, full provider integrations, advanced workflows, specialized UI, concurrency/recovery testing, production security and native Windows packaging. Use synthetic data only. Original RC4 and source archive unchanged. Do not install on the boss PC as a release.
