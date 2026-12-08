# Provisional requirement and business-rule register

**Status:** Working analysis IDs retained from earlier discussion, not exhaustive formal signed requirements. The REQ items below are primarily unresolved requirement clarifications; INV items capture source rules and proposed engineering interpretations. Do not treat them as new approved business amendments. Link exact source paragraph, acceptance examples, accountable owner and approval to each before coding. `BR-*` identifiers will be assigned to formally approved business rules without silently renumbering INV references.

## Requirements requiring clarification

| ID | Topic | Requirement / unresolved point | Candidate owner module | Gate |
|---|---|---|---|---|
| REQ-001 | Institutional isolation | DEC-008 approved one ecosystem; clarify future independent institutions, unit/center grants | Organization, Identity | Before model |
| REQ-002 | Receiving center vs allocation | Immutable receiving center; distinguish debt/enrollment allocation and adjustments | Finance, Enrollment | Before transfer/ledger |
| REQ-003 | Withdrawal calculation | Confirm 0/10/25/50% meaning, timing, credit, cheque handling and examples | Finance, Enrollment | Before withdrawal |
| REQ-004 | Instructor payroll formula | Obtain missing PDF and legal/accounting examples | Contracts, Finance | Before payroll |
| REQ-005 | Corrections and retention | Clarify midnight locks, privileged corrections, audit lifecycle | Finance, AcademicRecords, Identity | Before write workflows |
| REQ-006 | Cross-person transfer | Define permitted transfer of payment/credit/debt and evidence | Finance, Enrollment | Before transfer |
| REQ-007 | Payment callback and settlement | Obtain provider specs, settlement states, idempotency, reversal | Finance | Before payment |
| REQ-008 | Wallet semantics | Separate learner credit, rewards, instructor/author payables | Finance, CustomerRelations, ContentCommerce | Before balances |
| REQ-009 | Business code uniqueness | Term 5 digits, group/course codes, employer code, contract format, certificate codes; preserve leading zeros | Academic, Contracts, Certification | Before entities |
| REQ-010 | Discounts | Eligibility, stacking, expiration, bulk limits, contractual exclusion | Enrollment, Finance | Before pricing |
| REQ-011 | Class lifecycle | Visible/registration allowed before confirmation; clarify state transitions and downstream locks | Scheduling, Academic | Before groups |
| REQ-012 | Grade shares and calculation | Multi-instructor allocation, rounding, schemes, grade windows | Academic, AcademicRecords | Before grading |
| REQ-013 | Restrictions | Separate account, academic, registration and financial limitations | People, Identity, Enrollment | Before enforcement |
| REQ-014 | Role and scope matrix | Actions, fields, grants, delegation, reports and exports | Identity | Before protected slices |
| REQ-015 | Sensitive operations | OTP and approval policy, audit, escalation and exceptional overrides | Identity, Organization, Finance | Before sensitive writes |
| REQ-016 | Bank export formats | Obtain actual sample files, authorized delivery and encryption | Finance | Before bank integration |
| REQ-017 | POS discrepancy | Define settlement vs receipt matching and metric | Finance, Reporting | Before reconciliation |
| REQ-018 | Non-invoiced debtor report | Define authoritative debt and invoice distinction | Finance, Contracts, Reporting | Before reports |
| REQ-019 | Credential eligibility | Attendance/grade/payment eligibility, QR verification and revocation | Certification | Before issue |
| REQ-020 | Legacy migration | Source schema, cleansing, reconciliation, import authority | All modules | Before migration |
| REQ-021 | Retention | PII/financial/academic/log/attachment retention and deletion policy | Cross-cutting | Before real data |
| REQ-022 | NFRs | Performance, availability, scale, SLO, backups, RPO/RTO | Cross-cutting | Before server deployment |
| REQ-023 | Privacy | Data classification, masking, export controls, permitted development data | Cross-cutting | Before real data |
| REQ-024 | AI infrastructure | Local isolation, hardware, serving runtime, retention, no cloud fallback | AI | Before pilot |
| REQ-025 | AI scope | Distinguish source-explicit, reporting extensions and proposed use cases; owner sign-off | AI, process owners | Before pilot |
| REQ-026 | Legacy defects | Obtain current system requirements/defects, including cross-year and report issues | Relevant modules | Before relevant slices |

## Invariants and candidate enforcement

| ID | Topic | Constraint |
|---|---|---|
| INV-01 | Receipt attribution | Original receiving center of transaction never changes (SRC-001 P437/P642); authorized adjustments separate. |
| INV-02 | Book attribution | Book sales revenue/stock movements preserve original attribution. |
| INV-03 | Book refunds | Source specifies books are nonrefundable; define precise withdrawal treatment. |
| INV-04 | Attendance | No future attendance. |
| INV-05 | Instructor deadline | Instructor attendance same-day cutoff; later admin corrections audited. |
| INV-06 | Grade window | Official grade entry/revision within authorized windows or approved extension. |
| INV-07 | Codes | Required business codes unique within approved scope, preserve leading zeros. |
| INV-08 | Locks | Locked records change only through approved privileged correction and audit. |
| INV-09 | Contract discount | Source excludes contractual discounts; exact applicability requires clarification. |
| INV-10 | Execution gate | Defined class may accept registration; execution confirmation gates downstream instructor/payroll effects. |
| INV-11 | Conflict | Critical scheduling conflicts blocked atomically; warnings only with approved reason. |
| INV-12 | Activation | No national-ID default password or plaintext password SMS (P2041–44 revision). |
| INV-13 | AI authority | AI no official payments, grades, sends, grants, credentials or identity/status decisions. |
| INV-14 | AI secrets | No raw credentials/OTP/PII documents/payment identifiers or exam monitoring images sent to model. |
| INV-15 | AI numbers | Authoritative system computes values, AI explains with source and uncertainty. |
| INV-16 | Certification | Credential issued only against verified eligibility/records; unknown not eligible. |
| INV-17 | Access | Server checks action, scope, record and field permissions; no client-supplied authority. |
| INV-18 | Exports | Reports, attachments, links, subscriptions and exports obey same effective scope. |

## Example requirement definition template (not approved new requirement)

- Identifier and title; source file + exact paragraph/phase section; current source wording and normalized requirement; actor and scope; preconditions; input shape; successful outcome; business rules; error/unknown states; data sensitivity; side effects/transaction boundary; authorization; acceptance examples (positive/negative/concurrent); dependency; owner approval date; task and test evidence. When a rule is ambiguous, record alternatives and do not implement a guess.

## Initial acceptance examples to refine

Creating a unit with a permitted role returns the created record; an unprivileged user cannot create it. A classroom cannot reference a building belonging to another center. A retry of an already accepted payment cannot create a second receipt. Two overlapping reservations must not both commit. An export for center A cannot expose center B without explicit authorized cross-center scope. AI must not confirm whether an inaccessible person exists. These examples express intended quality constraints, not completed tests.
