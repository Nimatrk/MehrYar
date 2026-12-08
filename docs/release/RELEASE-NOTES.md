# MehrYar Phase 1 — local release candidate RC1 (not accepted for release)

## Evidence and scope
- Source: supplied `MehrYar-delivery.rar` (39 pages in 9 groups). Before changes: 4 typed organization pages, 17 JSON draft pages, 16 browser-only simulations, 2 report placeholders. Original README and architecture records are historical and are not rewritten as new approvals.
- RC1: 4 retained organization pages, 10 newly coded relational catalog pages, 25 disabled pages. Some of the 14 have deliberately restricted operations. This is **not the full Phase 1 product, not a fully provisioned database and not release-ready**.
- Ten new distinct EF Core entity/table mappings, foreign keys from terms to centers and books to education groups, five-digit term sequence, unique indexes, numeric checks, optimistic concurrency on catalog writes, server validation and soft archive. Existing organization migration retained. Audit table model added; new migrations must be generated/reviewed on the target workstation.
- Local one-account cookie authentication, server authorization, request header CSRF defense (no CORS), login rate limiter, CSP/cache headers, transaction-local EF audit event capture for successful business writes. No anonymous business endpoints or demo-draft route. Old `delivery_demo` data is not automatically migrated. Never use real PII or financial data in RC1.
- UI: Persian RTL login, no client role switch, refined design tokens and navigation, persistent catalog forms, status labels, blocked states instead of simulated success. Source 39-item menu retained. Original source menu is preserved in this package for comparison.
- Corrected original compilation issue: `Center.SocialLinks` and `OrganizationalUnit.SocialLinks` were string arrays while contracts, endpoints and existing migration use strings. Changed domain types to match existing model/snapshot.

## Verification
| Gate | Result |
|---|---|
| Archive extraction / source inventory | PASS (86 original source/config files extracted, excluding local caches, secret .env, IDE metadata and Git worktree pointer) |
| TypeScript project check (`tsc -b`) | PASS using the JS toolchain from the original archive |
| Vite optimized build | BLOCKED: archived node_modules contains Windows native bindings; Linux Rolldown binding unavailable |
| C# compilation / EF migration generation | NOT RUN: .NET SDK not present in this sandbox |
| PostgreSQL / Docker integration | NOT RUN: runtime unavailable |
| Browser/accessibility testing | NOT RUN: optimized frontend build unavailable |
| Security review / penetration testing / DR | NOT RUN |

## Critical release blockers and candidate design choices
- No production authentication: bootstrap-only, single local administrator, no database-backed accounts, no real IdP/MFA, server-side session revocation, RBAC/ABAC, center scopes, secure activation, or secret rotation. Cookie is HTTP-compatible only for loopback. Audit log is not tamper-evident and does not capture denial events, before/after fields or reasons. No internet exposure or Liara deployment is authorized by this package.
- Local process semaphore coordinates writes within one process only. No distributed concurrency guarantee; existing organization endpoints still lack optimistic version checks and paginated scoped reads. Catalog has a 10,000 row limit and frontend loads catalogs together. All data boundaries/limits require load and authorization tests.
- Reference data model retains source sections rather than inventing relationships between education levels/majors/specializations or employment concepts. Confirm required hierarchy, effective dates and history rules before release.
- Unique reference codes use exact normalized text (not a fully specified case/Unicode uniqueness policy). Term sequence globally allocated from 10000–99999; confirm scope/exhaustion policy. Locked terms cannot be reopened in RC1. Grading config excludes ambiguous mid/final formula; LMS sync and annual tax settings not exposed. Book catalog has price fields but no inventory or payments.
- Classroom edit/archive remains disabled pending OTP and audit/notification requirements. Financial configuration, people, authorization, approvals, schedules, surveys, discounts, registration links, planning, inventory/sales/reports remain blocked until real workflows exist. `PHASE1-TRACEABILITY.md` describes proposed entities and gates for each page.
- New EF migrations and SQL must be generated, inspected, applied and tested on a fresh isolated database before use. No DB dump, compiled app, production certificate or successful test evidence is implied. Migration strategy is Code First rather than hand-written schema drift.
- No production deployment files, payment adapters, SMS, LMS, Go or Rust services were added without contracts/validated scope. The newer master-plan adoption remains separate. No original repository was modified or merged.
