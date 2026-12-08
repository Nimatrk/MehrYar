# Liara upload verification

## Changed
- Exact preceding `MehrYar-CRUD-Liara-Delivery.zip` is the source baseline, preserved unchanged.
- Compiled the actual TypeScript/React frontend using its locked recovered TypeScript and production React modules with a portable build script. Docker copies the hashed assets and verifies SHA-256 rather than restoring npm/Vite at deploy time. This is production-mode React, not Vite's optimized output. No fixture server, synthetic authentication or mock business data.
- Root `liara.json`, Dockerfile, non-root runtime, port 8080, dedicated cloud database and scoped single-operator profile. Separate connection settings are assembled using NpgsqlConnectionStringBuilder. Existing full connection string remains supported. Runtime secrets are not bundled.
- Stable migration IDs are assigned only when creating missing migration sources. Existing migrations are not renamed. Cloud migration runs a packaged rollback-only SQL verifier before startup. The database is never automatically dropped or reset. MigrateOnStart remains explicit opt-in.
- Offline configuration helper creates an ASP.NET Identity V3 hash with 600,000 PBKDF2-HMAC-SHA512 rounds, random banking key, and private connection settings. Do not lose or rotate the banking key on an existing database without a plan. Helper is not part of served frontend.

## Actually passed
- TypeScript app and tooling type checks during portable build, all local source imports resolved, compiled assets emitted.
- 39 original menu IDs, 9 groups, 25 restored read routes, 38 command contracts and 91 typed entity registrations checked statically; 47 guarded generic CRUD, 14 dedicated CRUD/archive and 30 read-only/command-managed.
- SHA-256 manifest checked for each compiled asset. No frontend fixtures inserted.
- Chromium offline smoke of compiled login at desktop and mobile widths; unavailable backend fails closed, no uncaught JavaScript exceptions. No authenticated browser or hosted HTTP test performed.
- Configuration helper JavaScript tested in Node WebCrypto with a DOM harness: independent hash validation, 32-byte key generation, punctuation preserved in credentials, input/output clearing. Local file navigation in Chromium was blocked by managed browser policy, so full browser helper workflow was not verified here.
- Python AST parsing, shell syntax, JSON/YAML validation (TypeScript JSONC checked by tsc).

## Still unverified
- .NET Release compilation, Docker build, real migrations/constraint verification, PostgreSQL transactions, live CRUD, HTTPS reverse proxy behavior, actual Liara deployment, backup/restore and security acceptance. SDK/Docker/PostgreSQL binaries not available here and NuGet/npm DNS resolution failed. No Liara account access or cloud resources created. Existing acceptance harness must execute successfully on a Docker-enabled host, followed by hosted verification. Do not claim production certification. Use approved non-sensitive presentation data only; the database TLS Prefer setting does not guarantee validated TLS. Keep one instance, private database, and HTTPS edge redirect. Full enterprise release and multi-user authorization remain outside this scoped package.
