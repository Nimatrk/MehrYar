# Source-phase traceability (initial)

Every row maps SRC-002 phase UI specification to logical modules from STR-006 and relevant implementation gates. SRC-001 remains primary; this matrix is coarse-grained and must be expanded to individual source rules, acceptance criteria, tests and tasks before implementation. Actual SRC-003 task count is inventory, not completion. No source phase is implemented.

| Source phase | Functional scope | Candidate modules | Actual secondary task files | Planning gate |
|---|---|---|---:|---|
| 1 | Initial inputs | Organization, Identity, People, ReferenceData, Academic, Finance, Inventory | 4 | M1 draft; map missing inputs before deferral |
| 2 | Academic planning | Academic, Scheduling | 3 | Core planning; atomic conflict validation early |
| 3 | Registration and learner services | Enrollment, Finance, People | 4 | Capacity, pricing, payment, transfers |
| 4 | Finance / contracts | Finance, Contracts | 3 | Payroll formula and accounting rules required |
| 5 | LMS | Learning, AcademicRecords, Identity | 4 | Enrollment and content entitlement |
| 6 | Reporting | Reporting, all source modules | 5 | Authorized, defined metrics; no duplicated facts |
| 7 | Communications / support | Communications, Helpdesk | 5 | Message ACL, provider contracts, OTP |
| 8 | Workplace | Workplace, Communications | 5 | Shared messaging; file access |
| 9 | Physical attendance / grades | AcademicRecords, Scheduling | 0 | Technical draft mismaps as BI; restore source |
| 10 | Credentials | Certification, AcademicRecords | 5 | Eligibility, QR, revocation |
| 11 | Employer portal | Contracts, Finance, Enrollment, AcademicRecords, Certification | 5 | Portal consumes core modules; scope |
| 12 | Content commerce | ContentCommerce, Finance, Verification | 5 | Order/payment/entitlement/settlement |
| 13 | Employment | Employment, Verification, People | 5 | Verified skills and employer scope |
| 14 | Loyalty / CRM | CustomerRelations, Enrollment, Finance | 5 | Reward policy and acquisition source |
| 15 | Jibit verification | Verification, authorized callers | 5 | Early adapter only when needed |
| 16 | Live dashboard | Reporting | 5 | Snapshot/metric freshness |
| 17 | Schedule conflicts | Scheduling, optional Rust computation | 5 | Critical constraints needed already in phase 2 |

## Cross-cutting links

- INV-01/02/03/08 → finance, enrollment, inventory, reporting (phases 1/3/4/6/11/12/14); DEC-006/007; payment and transfer acceptance tests.
- INV-04/05/06/10/11/16 → academic planning, attendance, credential and employer flows (2/5/9/10/11/16/17); DEC-005/007; time and concurrent reservation tests.
- INV-12/17/18 → all phases; DEC-008/009/010; scope, role and recipient tests.
- INV-13/14/15 → all AI entry points; DEC-015; 14 appendix acceptance tests, no model authority.
- Missing SRC-003 phase 9 tasks are a traceability gap, not authorization to abandon physical records. Advance BI remains proposal only.

## Traceability workflow

Before a task becomes Ready, record exact source reference, REQ/BR identifiers, design decision, task ID, acceptance test name/expected result, and evidence after implementation. Record exclusions and deferred scope explicitly. Replace broad rows with detailed mappings over time without altering original phase numbering.
