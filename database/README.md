# MehrYar Phase 1 — database reference

> The design history below describes the earlier RC5 model. Current execution instructions are in the Provisioning section and root README.

## Scope and status

This is a Code First persistence-model expansion, not a fully functioning application or a verified release. It covers the storage needs identified for all 39 Phase 1 prototype pages, including shared dependencies. The source of scope is RC1's preserved `docs/release/source-menu-inventory.json`, original requirements register and Phase 1 traceability. The original signed requirements document and actual provider contracts are not included as source documents in this candidate; requirements ambiguities remain open. No live database was created here.

- 15 existing RC1 tables retained; 76 new typed tables, for 91 business/audit tables across 11 domain schemas. EF history tables are additional technical objects.
- 153 new FK definitions (including composite FKs), 93 new check constraints, 82 new unique keys/indexes, 16 explicit query indexes plus EF FK index conventions.
- Organization and catalog contexts retain table ownership. `Phase1DbContext` owns the 76 new tables across eight domain schemas. It maps key-only external references to the existing schemas with `ExcludeFromMigrations`. A separate `phase1_data` schema houses the context's migration history, not business data.
- All new tables have GUID PKs and UTC creation timestamps; PostgreSQL types include exact decimals, dates, timestamptz, bounded strings, bytea, and integer quantities. Restrictive deletion prevents cascading removal of referenced records. Some association tables use additional composite alternate keys to enforce consistency of context.
- Existing login remains a local bootstrap login; RC4 commands persist a local operator account reference, not full identity enforcement. No plaintext credentials, national IDs, or bank numbers are introduced as columns. Ciphertext/digest columns are storage contracts; approved encryption, keyed digests, key rotation and secret provider must be implemented before storing real personal data. No default secrets or fake provider records are seeded.

## Files

- `phase1-model.py`: deterministic authoring source for new typed C# entities/configuration and review artifacts. No external Python dependencies.
- `phase1-schema.json`: machine-readable new schema and external dependencies.
- `TABLES.md`: full new table/column/key inventory.
- `REVIEW-ONLY-new-tables.sql`: PostgreSQL DDL preview generated from the same spec; **do not execute alongside EF**. Existing tables are not included in this preview.
- `verify-schema.sql`: physical database verification (all 91 table names and UUID PKs, 556 new-model column types and nullability rules, 98 explicit index/key expectations, all 153 new FK definitions, all 93 new check names, selected positive/negative integrity tests rolled back).
- `DOMAIN-RELATIONS.md`: relationship map and all-page mapping.

## Provisioning — current acceptance candidate

Use [the Windows acceptance launcher](../ACCEPTANCE-WINDOWS.md) or `sh scripts/run-acceptance.sh` from the root on an isolated Docker host. The current local test database is `mehryar_crud_release`; the hosted profile test database is `mehryar_crud_cloud`. Use the correct profile-specific verification SQL (`verify-crud-schema.sql` or `deployment/liara/verify-schema.sql`). The older `verify-schema.sql` and design notes are retained as historical engineering references and are not the current runtime instructions. Never reuse earlier RC databases or delete their volumes to resolve migration errors. Review migrations before release; test backups and restoration separately.

## Constraints that require additional implementation or review

- Scheduling: atomic exclusion constraints or locking for overlapping instructor/classroom reservations; verify room center equals course term center, time zone and Persian-calendar rules, holidays, cancellation semantics.
- Finance: approved currency and monetary rounding (amount scale 4 is provisional, no hard-coded local-currency default), tax bracket overlap and yearly rules, verified payment events and amount reconciliation, discount eligibility/stacking and use limits. No book refund workflow is enabled because the requirements register states nonrefundable books; approved correction/withdrawal semantics are needed.
- Inventory: atomic update of balances/reservations plus ledger append with transaction/row locks or optimistic concurrency and retry; `version` is a concurrency token but application must change it on every update. Nonnegative row constraints and same-center/book composite FKs do not alone prevent overselling or guarantee ledger reconciliation. Restrict destructive changes and implement reversal policy. Preserve original sale receiving center.
- Identity/privacy: IdP and real permissions enforcement, authenticated actor, revocation, secure OTP/challenge consumption, password/session security, audit append-only policy, encrypted backups and retention. A grant with neither unit nor center is a proposed organization-wide scope; do not activate without policy approval. The existing bootstrap login is unchanged and does not implement these contracts.
- Evaluation: immutable published versions, response access/privacy and eligibility, scoring, role-specific approvals, and published assignment workflow.
- Planning: total must equal category breakdown under a transactional service rule. Require approved reporting definitions, reconciliation and scoped export before reporting endpoints.
- Catalog/person references: RC1 reference data uses sectioned catalog tables. Validate section/type when referencing education, job and acquaintance definitions. Normalize hierarchy after business approval. Key-only external entities are read-only references by convention, not a security boundary.
- Integration: outbox/inbox dispatch and retries, encrypted payload/PII policy, idempotency expiration, external LMS/SMS/bank contracts and real credentials, correlation/auditing. The new job tables do not constitute a working integration.
- Migration: existing records have no automatic upgrade/import; this package targets a new isolated DB. Review data import and retention before migrating real data. Schema migration ownership across modules should be reconsidered as modules are split in the official architecture; the grouped expansion context is an incremental candidate decision, not a permanent architecture approval.
