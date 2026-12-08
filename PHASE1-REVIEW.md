# MehrYar Phase 1 release review

## Release decision

The candidate supports one operator and one application replica. Production sign-off for a particular host still requires validation of that host’s HTTPS ingress, database TLS, backup recovery and intended data use. Multi-user authorization and live payment processing remain outside the delivered edition.

## Defects corrected

| Impact | Finding | Correction and evidence |
|---|---|---|
| Release blocker | EF migration generation renamed only one partial class. The next build failed with CS0115. | The archive includes fixed migration classes, designers and snapshots. The release build checks the models. All three contexts migrated a new PostgreSQL 16 database and passed physical-schema validation. |
| Release blocker | Creating a person and immediately updating it with the returned version produced HTTP 409. PostgreSQL stored fewer timestamp digits than the API hashed. | The mutation now reloads the committed representation inside its transaction before returning the token. Acceptance compares create and update tokens to subsequent reads and checks stale writes. |
| High | Two open organization editors could silently overwrite each other. A catalog editor could submit a newer version than the one it opened. | Organization updates and deactivations compare a version under the single-replica write lock. The editor sends the version captured when opened. Existing organization API clients must supply the returned version as a query parameter on PUT and deactivate. |
| High | The portable web process used the PostgreSQL bootstrap superuser. | A separate provisioning job grants the application login table-level access. An inspection confirmed the login lacks superuser, database creation, role creation, audit update/delete and migration-history insert privileges. Existing portable installations must add MEHRYAR_DB_APP_PASSWORD to the private environment file. |
| Correctness | Record lists containing only references could appear empty, delete errors hid the list, and frontend lint failed. | Empty searches now show every row. Mutation errors leave rows visible. Request state and editor state were corrected, lint passed, and Vite rebuilt the shipped assets. |
| Validation | Catalog text limits could exceed a mapped column, and PostgreSQL could silently round generic decimal inputs. | The server checks column length and numeric scale before saving. |
| Operations | Readiness probes repeatedly checked compiled migration snapshots. Build-time migration generation also allowed future rebuilds to change a baseline. | Snapshot validation runs at startup and migration time. Readiness still checks database connectivity, migration histories and physical columns. The export task uses the shipped migrations. |

## Verification

The .NET 11 locked restore and release publish passed. Frontend lint, TypeScript, Vite, asset checksums and the three source/packaging checks passed. The npm and NuGet dependency audits reported no known vulnerabilities in the scanned dependencies. This environment required its build proxy CA as a temporary BuildKit secret during restore.

Both application profiles served all 91 record read routes and all 39 page data routes against PostgreSQL. Write tests exercised related records, stale versions, restricted deletes, command retry and hosted logout. Chromium passed sign-in, person create/edit/delete, mobile navigation and logout. A PostgreSQL custom-format backup restored into a separate database with the same 23 audit IDs. These checks cover selected workflows. The Windows PowerShell 5.1 launcher, live hosting and production-volume performance still require verification.

## Packaged image

The Linux amd64 image has ID `sha256:4f10603cf2400a71c6aaac40381a85b80af1dde579723721ef679edb83cf6359`. The same image passed the local and hosted-profile Docker Compose suites using PostgreSQL 16 Alpine. Both suites verified migration replay, schema checks, persistence across application container restart, stock allocation and retry, quote limits and cancellation. The hosted suite also verified that a logged-out session was rejected. The hosted-profile tests used a loopback connection with the configured host and origin.
