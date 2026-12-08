# RC2 database expansion / cleaned UI

This candidate combines the preceding prototype-navigation cleanup with the new Phase 1 persistence model. Original RC1 archive is unchanged. The 25 blocked prototype pages are excluded from navigation and routing; 14 service-backed pages remain, still subject to full testing. New tables are not wired to API workflows or UI and must not be used as evidence of working services.

The 76 new typed entities are defined in `Modules/Phase1Data`. Migrations are generated on the development machine using the existing .NET/EF Core toolchain. The package includes a model generator, new table inventory, review-only SQL and verification SQL. It uses a fresh database and volume with port 55434. No source branch merge, runtime migration, database provisioning or deployment was performed.

## Verification

Static checks: model generator validates reference targets, composite key arity/columns, and alternate key existence; generates deterministic code and inventories. Further static validation is recorded in database/STATIC-VALIDATION.txt. .NET SDK, PostgreSQL and Docker unavailable here, so C# compilation, EF migration generation, actual SQL execution, UI runtime after cleanup, concurrent business transactions and end-to-end testing remain unverified. No final release claim.

The requirements register lists unresolved domain policies and provider contracts; schema choices are candidate defaults where requirements are missing. See database/README.md for open gates and DOMAIN-RELATIONS.md for all 39 page storage mapping. Historical RC1 docs are retained for traceability, not current status.
