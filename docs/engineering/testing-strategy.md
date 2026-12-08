# Testing strategy and quality gates

**Approved direction:** GOV-07 and DEC-014. Tools are candidates until verified. No test counts or coverage percentage promised. Actual evidence required. A compilation smoke test is not a business integration test.

| Test category | Typical tool / evidence | Purpose |
|---|---|---|
| Domain/unit | xUnit candidate, native Go testing/Cargo test | Invariants, calculations, deterministic algorithms and failure cases |
| Relational integration | PostgreSQL + Testcontainers candidate | FK constraints, uniqueness, transactions, locks, migrations, rollback, persistence |
| API | ASP.NET test host / real dependency integration | HTTP contract, validation, auth, error mapping, trusted actor, scope |
| Architecture | Dependency tests | Prohibited refs, module boundaries, shared building blocks |
| Contract | OpenAPI/Protobuf/event checks | Compatible client/schema, no drift, idempotency |
| UI | Vitest/Testing Library candidate | State, validation, RTL, accessibility, errors |
| E2E | Playwright candidate | Complete authorized and denied workflows |
| Security/concurrency/recovery | Targeted tests and logs | Duplicate callbacks, overlapping reservations, leakage, retry and restore |

## Priority test scenarios

Organization cross-center invalid FK and scope; authorization grants/revocation/wildcard/delegation, resource existence disclosure; payment duplicate/wrong amount/unknown/out-of-order callbacks and rollback; original receipt center unchanged after transfer; concurrent stock/reservation updates; future attendance and cutoffs; grade window and official revisions; public credential QR minimal output and revoked state; reports date basis and unknown values; recipient/attachment/message ACL; AI 14 source tests and core outage resilience. Validate source-specific examples with business owner before coding. EF InMemory provider cannot prove PostgreSQL behavior. Use separate synthetic test data and isolated DB volumes; never target production. Security checks include denied paths, not just successful UI.

## Acceptance evidence format

Record task ID, commit, version/OS, command, expected behavior, actual output/test result, date, limitations, reviewer and follow-ups. Preserve relevant sanitized results, not full raw private logs. If a test fails, capture reproducible error; fix or block rather than mark passed. Conditional pass explicitly records remaining check and gate.

## DoR / DoD

DoR: linked source/approved requirement, objective, scope and non-goals, prerequisite decisions, design/permissions, acceptance examples and environment. DoD: behavior implemented, reviewed, build and appropriate tests pass, security and database guarantees verified, failure modes exercised, docs/traceability/log updated and change committed. Documentation decision tasks use approval/review evidence. Phase completion requires all in-scope tasks and explicit approved deferrals. M0.4 smoke tests prove installation/build, not deployed app. M0.10 verifies clean setup and integrated skeleton.
