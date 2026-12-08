# M1 — Business Foundations / Phase 1 (draft)

**Status:** Proposed decomposition; not approved or started. Primary source: SRC-001 initial-input menus; cross-check SRC-002 Phase 1 and four SRC-003 task drafts. M0 engineering foundations precede M1. Do not simply implement the four older task files.

## Objective and prerequisites

Deliver secure, validated basic institutional configuration and foundational business data for later academic/financial workflows. Start small and grow vertical slices. Before protected write features, establish minimal real authentication/authorization, resource scopes and audit; the exact ordering of bootstrap administrator, Person/Account and first unit must be designed, not assume a user exists before organization or vice versa. Before persistence define identifier types, required fields, normalization, unique constraints, retention and scope-aware FK enforcement. Do not implement payroll, payment execution, full enrollment or AI merely because later modules depend on them.

## Candidate task groups

| Group | Proposed scope | Key acceptance gate |
|---|---|---|
| Foundation identity bootstrap | Initial administrator creation, account/session, basic scoped grants, trusted actor context and audit | Synthetic users; no default national-ID password; deny by default; bootstrap path controlled and documented |
| Organization 1.1 | Unit create/list/update; center create/list/update; building and classroom slices; equipment and availability | Correct unit/center/building relation, field validation, scoped reads/writes; classroom OTP and audit per approved policy |
| Financial configuration 1.2 | Center bank accounts, POS terminal and IPG provider configuration; masking and credential storage | Center ownership, exact identifier handling, no secret leakage, no real payment execution; provider contracts needed for integrations |
| Reference data 1.3 | Education, employment, classifications, academic groups, terms, grading templates, calendar | Global vs scoped/effective values; code uniqueness and locked terms; no generic uncontrolled lookup dump |
| People / permissions 1.4 | Person, business profiles, instructors/applicants/assessors/availability, learners, system users, role/grant scope | Shared person identity, distinct profiles and session, safe activation, explicit role matrix, revoke and delegation tests |
| Remaining initial inputs | Surveys, restrictions, discounts/registration links, center targets, certificate types, objections, books/inventory/sales, compensation/tax config | Map every source item; allocate to appropriate domain and dependency; defer explicitly only after review |

Proposed first business slice: create and list organizational units with minimal real permissions, persistence and audit, UI and tests. Avoid a Rust graph call for fixed hierarchy; use typed relational constraints. Subsequent centers/buildings/classrooms incrementally. Early architecture tests verify no prohibited references. For each slice, write task spec with source anchor, fields and allowed transitions, permission action/scope, request and response, domain invariants, validation, migration, test cases, UI behavior and failure handling. User implements in guided mode.

## Example gate for organization hierarchy (proposed)

- A center references an existing permitted unit; buildings refer to a center; classroom references one valid building. Cross-center inconsistent foreign keys rejected. Avoid duplicate unit/center IDs inside child entities unless enforced for integrity.
- Authenticated actor with correct permission and scope can create/view/edit only allowed records. Unauthorized actor/forged scope is denied. List/export filtered on server. Audit trusted actor, time, change and reason without sensitive fields.
- Source classroom edit/delete OTP and superadmin notification enforced after owner clarifies deletion/archival and authorization. Notification delivery must not become sole audit evidence. Tests cover invalid input, unauthorized scope, invalid relationships, duplicate code/name according to approved rules, concurrency and retention.
- Migration generated/reviewed, real PostgreSQL integration, API test, UI if relevant, docs/commit. No blanket success from mocked persistence.

## Completion criteria

Trace every Phase 1 requirement to implemented, approved deferred, or blocked item. All implemented slices satisfy charter DoD. Business owner validates source fidelity and data/security rules; no unresolved high-risk issue inside completed scope. Remaining phase 1 functionality explicitly scheduled. No arbitrary timeline or assertion of complete Phase 1 based on directory tree.
