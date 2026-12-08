# MehrYar Phase 1 — RC4 functional integration candidate

## Scope and evidence

All 39 original menu IDs, order, titles and nine groups have been restored from the preserved `source-menu-inventory.json`. The RC3 organization and catalog endpoints and their 14 pages remain intact. Twenty-five additional pages now have explicit query routes and 38 allowlisted command implementations across 23 of those pages. Two pages are database reports. This is a source implementation, **not a verified 39-page release**. Each returning page states its known functional boundaries in the UI. No generic arbitrary-table CRUD, browser-only business record persistence, simulated provider calls, fabricated payments, or synthetic success is included in application source.

The 91-table RC2 model is preserved byte-for-byte, including 76 Phase1DbContext-owned tables and 15 earlier tables. Code First remains authoritative. No new schema requirement has been silently assumed; where storage is insufficient or policy/provider contracts are absent, functionality is deliberately gated. RC4 uses its own `mehryar_rc4` DB, PostgreSQL loopback port 55436, Docker volume and cookie name. Startup refuses other database names. No DB has actually been provisioned in the authoring environment.

## Service coverage

| Returning page | Implemented source operations | Still required for full release |
|---|---|---|
| `bank_accounts` | encrypted inactive IBAN record (checksum, AES-GCM, keyed digest), inactive POS metadata, safe reads | approved key lifecycle, bank verification/name lookup, masked display, actual POS/IPG credentials, rotation and connectivity |
| `edu_calendar` | course definitions and draft courses, instructor assignment, individual session with same-center classroom capacity and overlap checks | recurring generation/preview, official holidays, Persian calendar, confirmed course lifecycle |
| `instructors` | basic person/profile and qualification records | full six-tab record, secure national ID/contact/deduplication, bank and document storage, activation |
| `applicant_approval` | submit, approve/reject, atomic pending instructor conversion and decision history | bulk approval and verified identity/enrollment policies |
| `placement_examiners` | person/center assignment and period validation | authorization/qualification policy and national-ID search |
| `instructor_availability` | non-overlapping UTC availability request | month/calendar UX, approval and availability enforcement |
| `system_users` | pending external identity account record | real external IdP, account activation, organizational access enforcement |
| `learners` | basic person and learner, student profile | full profile, encrypted personal identity/contacts, document upload, secure activation |
| `account_control` | suspend existing active external record, revoke stored sessions, history | live IdP and real session validation/revocation, OTP/recovery, actual external login; no external login is active in RC4 |
| `access_levels` | create inactive role definition, read grants/permissions | approved RBAC/ABAC matrix, real enforcement, delegation and activation |
| `learner_restrictions` | category and pending restriction requests | independent second approver, enforcement/appeal/revocation |
| `eval_forms` | create form/version, numeric question, new draft version, publish only when weights total max | other question types/options, response scoring and privacy |
| `instructor_eval_assign` | assign published instructor form to linked instructor/course and time window | actual evaluator identities, response UI, scoring |
| `course_survey` | assign published learner survey form to course and period | enrollment/eligibility, private response capture, results |
| `discount_types` | fixed/percent policy, general/special values, total and individual limits, optional dates | owner-approved pricing, currency/rounding and managerial/stacking rules in checkout |
| `discount_assign` | individual assignment to eligible record and revocation | Excel preview, group/course assignments, codes, checkout redemption and enforcement |
| `course_reg_link` | persist random unpublished link identifier | public registration destination, secure publication, enrollment and click metrics |
| `term_schedule_link` | persist random unpublished schedule identifier | published schedule destination, link lifecycle, click metrics |
| `center_vision` | annual draft plus eight category counts, transactional server-computed total | actual performance/reconciliation, approval and inbox delivery |
| `book_allocation` | fulfill approved request, atomic per-center stock balance, allocation lines, ledger append, optimistic version and replay checks | central warehouse/source accounting, organization permission/segregation and concurrency acceptance |
| `book_sales` | create unpaid single-item order with real catalog price, same-center stock availability and no decrement | multi-item cart, real payment/POS verification, reservations/expiry, atomic paid sale, discount redemption |
| `sales_management` | cancel unpaid order only when no payment/reservation exists | authorized invoice amendments with payment/stock reconciliation |
| `sales_report` | recorded paid/amended sale line projection plus confirmed payment records | complete reconciliation, report scope, official period filter/export; report is not audited revenue |
| `inventory_report` | database stock, reserved and available, paid quantities, reorder flag and current catalog valuation | historical costing, amendments/reconciliation and acceptance |
| `book_requests` | submit single-item request, approve/reject, separate fulfillment command | multi-item UI, segregation of duties, central warehouse policy |

## Engineering choices and boundaries

- Local bootstrap admin authentication remains the only effective access policy. On the first successful RC4 command, a corresponding persisted actor person/account is created inside that same transaction; it is not an external identity or a fabricated approver. No production authorization claim is made. Roles are inactive until a policy/identity integration exists. Pending restrictions cannot be applied or independently approved with the one local identity. The app is for synthetic data only.
- Query endpoints project explicitly selected properties. They do not serialize ciphertext, digest, session tokens or provider secrets. Commands parse exactly the allowed fields, validate input, verify references where applicable, use a single local write gate and a serializable Phase1Data transaction, persist idempotency records, and invoke the existing audit interceptor in the same commit. Organization/catalog lookups use separate contexts while holding the same local gate; this is not a distributed lock or cross-context serializable guarantee. Restrict DB access to the application. Review retry, multiple process and failure semantics before scaling.
- Bank enrollment accepts an operator-supplied **unverified** bank name and checks IBAN checksum only. Key is optional protected configuration; without valid key command fails closed. Data stored as version byte, nonce, tag and ciphertext; HMAC uses a separately derived digest key. AAD is center GUID. No full bank number or PAN is printed or read back. No live bank name lookup, card storage or key rotation is implemented. Do not enter real information.
- IDs are random; idempotency keys reject successful replay rather than returning an invented success. The form retains its key on failure. No payment endpoint can manufacture a verified event; an unpaid order is not a stock reservation or a sale. Currency IRR is a provisional interpretation of the original report wording. Amount rounding and finance approval remain gates.
- UTC timestamps are explicitly labeled. Date fields use Gregorian input; target year is explicitly Persian. No claim of Persian date conversion. Read projections cap result size at 10,000 rows per section. The UI offers local search/paging and print of the currently rendered rows, not official server-side exports. Some reference labels and columns still require UX refinement.
- The 14 earlier pages are unchanged and have their existing unresolved classroom OTP, map, LMS, grading and annual compensation gaps. The original signed requirements document and real integration contracts were not supplied in this source archive; the preserved menu inventory and provisional requirements register are the basis for this implementation.

## Evidence and acceptance

`RC4-STATIC-TESTS.txt` records actual static and Chromium fixture checks. TypeScript noEmit passed with recovered dependencies; the native Vite/rolldown production build was not executed successfully in this Linux environment. Chromium rendered all 39 routes with an isolated fixture that rejects all writes. This does not test the .NET API or PostgreSQL. Neither dotnet, psql nor Docker is available here, so C# compilation, migrations, physical schema tests, API integration, real concurrency/audit and restart persistence are all pending.

On an engineering PC, follow `RUN-LOCAL-RC4.md`, generate/review/apply migrations, run `database/verify-schema.sql`, then run `scripts/Test-RC4Routes.ps1`. The PowerShell script exercises all 39 read routes, anonymous denial, duplicate operation rejection, person/learner persistence, immutable published form versions, discount assignment/revocation. It has not been run here. Extend with allocation ledger reconciliation, insufficient inventory, double allocation, stale transaction, bank key failure, audit consistency and restart persistence before any release. Complete and verify remaining functionality, provider integrations, multi-user access, backup/restore and native Windows installer; only then use actual data or deploy on the boss's PC.
