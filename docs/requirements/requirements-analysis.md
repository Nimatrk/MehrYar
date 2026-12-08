# Business and functional requirements analysis

**Status:** Analytical consolidation of prior review, not an approved change to SRC-001. SRC-001 controls; SRC-002 provides phase/UI detail; SRC-003 provides a draft engineering implementation. The 17 phase labels below are source functional categories, not an approved implementation sequence. Use [source inventory](source-inventory.md) to locate original phase specs. Detailed field-level mapping, source contradictions and owner approvals still required before individual feature implementation.

## Product context

MehrYar is an institutional education operations system for جهاد دانشگاهی. Multiple units, centers, buildings and classrooms participate in education administration, registration, learning, financial transactions, attendance, credentials, employer services and internal work. Actors include super administrator, unit/center administrators and staff, instructor, learner, employer and public users. Some people may have multiple roles/profiles. One institutional security boundary is approved initially; scoped centers are not automatically tenants. Portals and reports must consume authoritative domain state rather than maintain competing business records.

## Phase-by-phase functional review

### Phase 1 — Initial inputs / ورودی‌های اولیه

Source anchors: SRC-001 paragraphs 3–10 organization, 13–25 bank/POS/IPG, 26–38 groups/terms/education/job; later initial inputs sections cover instructors/users/learners, access, books and business configuration. SRC-002 phase 1 is extensive (previous review counted 39 prototype pages).

- Organizational unit details: name, communication, address, logo, economic ID, manager, postal code and site. Create, view, edit. Centers belong to units; buildings to centers; classrooms to one building. Center list by unit or all authorized units, editing/printing/sharing with recipient authorization.
- Buildings have location, contact/address, ownership type. Classrooms have type, floor, capacity, availability hours, equipment, computer specifications, seating, extra seats, teacher desk/chair, cooling/heating, windows, conference capacity and decoration. Source specifies OTP verification for classroom edit/delete and change notification to superadmin with actor/time/change (P10); define exact workflow and retention before implementation.
- Banking: bank account, IBAN/account/card, bank recognition, branch, purpose (POS/IPG/both), PSP, terminal, merchant, serial, model/connection, gateway provider and security key. Separate account from payment-channel config; credentials require recoverable encryption when used for service authentication, not merely display masking. Source says encrypted or hashed (P24); resolve storage semantics, key management and authorized exports.
- Educational groups with user-defined code, terms by center/year/season, custom name, learner visibility, hidden status, lock and privileged unlock; source demands unique five-digit term code (P31). Dictionaries for degree/field/specialization, jobs, employer/location, grading templates and calendars. Distinguish shared classifications, scoped values, effective-dated policy and fixed system enum. Grading schemes include final only, average midterm/final and average multiple inputs; formula/precision needs approval.
- Instructor profiles/application review, placement assessor, competency and availability (08:00–23:00 including weekdays as source specifies), contracts and workload. System accounts, profiles, restrictions, user/role/permission management. Learner profiles with distinct academic/financial contact. Source initially describes national-ID default password and SMS (e.g. P203, P1322), explicitly revises this at P2041–44; implement short-lived single-use activation and user-selected password, not plaintext password delivery.
- Surveys, registration limitations, discounts, registration links, center targets, certificate types, objection categories, books/inventory/sales, compensation/tax parameters must be traced, even though technical draft Phase 1 has only four tasks. Books include catalog/allocation/sales/management/reports/inventory/requests/aggregate functions; sales stock movement and attribution are authoritative. Not all these belong to first M1 implementation; allocate explicitly with dependencies and owner approval.

### Phase 2 — Courses and academic planning / درس و برنامه‌ریزی ترم

Course catalog → term offering/group → sessions; prerequisites must be acyclic; user-defined course code and derived group code need exact uniqueness scope. Group instructor assignments, room/online platform, availability, dates/holidays, capacity, pricing, class type, planned/confirmed execution, publication/visibility, transfers and workload. A class defined but not execution-confirmed can be visible and allow registration; confirmation triggers instructor workspace/payroll/related computations, not deletion of already received cash. Distinguish published, open for registration, confirmed to execute, completed and cancelled states. Source has cross-year scheduling concerns; use explicit local dates, Jalali conversion and holiday/Friday handling. Instructor grading shares need total/rounding rules. Critical conflicts must be checked early (Phase 17 dependency) and enforced at commit; solver advisory result is not a reservation.

### Phase 3 — Registration and learner services / ثبت‌نام و خدمات فراگیر

Placement assessment and history, 6-month repeat warning/confirmation, assessment center vs registration center. Registration capacity checks and authorized override, payment through POS/receipt/cash/cheque/online, discounts and contract association, learner transfers, withdrawal/refunds and retained credit. Keep assessment, enrollment, payment and entitlement separate. Unknown provider status never means success. Discounts percentage/fixed, expiry/use count/stacking, discretionary and bulk/code, contractual exclusion (clarify precise scope). Transfer of obligation must not rewrite actual receipt location. Withdrawal values 0/10/25/50% need authoritative interpretation (penalty vs refund); exclude book refunds and relevant immature cheques as source directs; require explanation and correction trail. Do not invent finance formula. Registration restrictions should distinguish academic, finance, enrollment and account status.

### Phase 4 — Finance, contracts and employers / مالی، قراردادها و کارفرما

Instructor permanent/temp contracts, theoretical/practical hours, rates, insurance, tax and payroll; missing compensation formula referenced by source. Employer contacts/signatory/buyer, contracts (whole group vs participant contracts that may mix with ordinary registration), guarantees, invoices, VAT/no-invoice path, receipts, checks, reconciliation, debt and adjustments. Actual receipt center invariant explicitly stated in SRC-001 P437 and P642. Track date of receipt vs record/processing date. Source has midnight lock and privileged correction rules; clarify center time and audit. Preserve original facts with authorized reversals/adjustments, not destructive rewriting. Payment callbacks must be bound to expected order/amount/currency/provider/account, idempotent and verified. Separate learner credit, rewards, instructor payables, author settlement; don't collapse different legal/accounting meanings into one generic wallet. Exact Rial arithmetic; clarify rounding, taxes, ledger and accounting integration.

### Phase 5 — Online education and examination / LMS

Single sign-on and authorized enrollment/entitlement, course content/versioning, SCORM/xAPI candidate integrations, sessions, assignments, question banks, randomized quizzes, monitoring, grades and appeals. Core identity/enrollment own access; LMS consumes approved membership. Separate attempt data and official academic record approval. Proctoring signals or similarity are evidence for human review, never automatic misconduct verdict. Sensitive watermarks, national ID, phone, monitoring images require data minimization and policy. AI cannot access exam answers or peers' submissions outside authorization.

### Phase 6 — Reporting and management

Server-side filters, column selection, totals, printing, Excel and charts, authorized source rows, time range/date basis and freshness. Type-aware aggregation; percentages need valid denominator; missing data is not zero. Preserve fixed receipt center (SRC-001 P642); separate current enrollment/beneficiary allocation and adjustments. Reports use announced vs confirmed groups appropriately. Center performance and targets; source differentiates public/contract, general/specialized, physical/virtual. Source acquisition tracking should begin in earlier workflows. AI explains authorized aggregates, not recompute or invent authoritative numbers. Advanced BI additions in SRC-003 phase 9 are not replacements for attendance.

### Phase 7 — Communications and support

Tickets, assignments, SLA, knowledge, inbox, internal chat, SMS OTP/bulk/campaigns/voice and provider delivery status. Pishgam Rayan requested integration, actual contract missing. Separate human messages, transactional notifications and helpdesk workflow; one canonical messaging capability where possible. Tenant/unit/center/participant recipient and attachment access enforced by server. OTP short-lived, purpose-bound, replay protected; no password/national ID in message. Record delivery outcomes, opt-out/consent policy where relevant, retry safely, no AI-triggered sends.

### Phase 8 — Workplace and internal documents

Action center, personal/group chat, task boards, calendars, meetings/minutes, circulars with acknowledgments, drive, internal directory, نو آفرید daily digest. Work items reference authoritative business tasks rather than clone state. Source prototype specifies up to 100 MB attachment; confirm policy and infrastructure capacity before implementation. Validate content type/size, access, isolation, malware scanning and retention. Chat overlap with phase 7; MiniChat candidate relationship requires independent explicit integration decision. No changes to MiniChat from this analysis.

### Phase 9 — Physical attendance and grades / حضور و غیاب حضوری و نمرات

Authoritative scope from SRC-001/SRC-002, missing/misclassified in SRC-003. Instructor attendance cannot be recorded for future sessions; instructor same-day cutoff and administrator correction with audit; no future attendance even for elevated roles unless approved source exception. Grade entry window, extension/locks, authorized revisions, manual first-rank handling and official outcome. Source references reminder at 22:00 same day; clarify whether attendance/grade reminders and local timezone. LMS grades and physical grades feed one academic-record authority. Certification, B2B portal and dashboard depend on this scope. Restore correct requirements mapping; advanced BI proposal separate.

### Phase 10 — Participation and digital credentials

Participation confirmation vs education/teaching/digital certificate, distinct eligibility, codes, QR and public minimal verification, revocation and correction. Unknown/insufficient evidence not eligible. Source records, grading, attendance and financial clearance rules must be explicit. Public output minimal; prevent leaking private learner data and unauthenticated enumeration; rate-limit. Certificate templates and code uniqueness need decisions.

### Phase 11 — Employer portal (B2B)

Employer organization → contract → authorized buyer/representative → course/employee scope. Employer HR and finance access differ. Contract referrals, employees/training attendance/grades, certificates, invoices and payment dashboard. Consume Contracts/Enrollment/Finance/AcademicRecords/Certification; portal must not replicate them. Verify user can access contract/employee scope before every row/export/link. Mixed class membership supported by actual domain contract rather than a single course-level flag.

### Phase 12 — Public content production and sale

Creator registration and verification, content review/arbitration, versioning, catalog, cart/order, payment, purchase entitlements, wallet/settlements. Separate financial events from access entitlement. Revenue share example (30/70) is illustrative, not approved fixed policy. Refund and creator settlement need owner-approved rules, immutable accounting history, copyright and content access. AI public index metadata/previews only, not reconstruct paid content.

### Phase 13 — Employment and employer market

Employment profiles, verified vs self-claimed skills, CV, vacancies, review/verification/payment/application workflows and course recommendations. Employer approval and scoped access, human review of candidate matching. Avoid recommending courses already enrolled where applicable. No AI-derived identity or rejection decision; protect resume data and attachments.

### Phase 14 — Loyalty, referrals, waitlist and CRM

Customer club, lead acquisition, friend referrals, waitlists and follow-up, rewards and loyalty transactions, center targets. Define triggers, award timing, eligibility, expiration, reversal and fraud controls. Rewards are not automatically equivalent to withdrawable learner cash. Capture source/acquisition facts during enrollment. Respect communication consent and permissions.

### Phase 15 — Verification services (Jibit)

KYC/KYB/OCR, bank/IBAN/card/check checks, open banking as contracted. Shared integration adapter/service rather than duplicate per-domain code. Provider result states include verified/not verified/pending/unavailable; unknown is not verified. TTL/cache validity, cost/quotas, mandatory vs warning checks, audit, privacy, retention and authorized manual exception. Contracts and real provider access missing. Sensitive raw verification data must not reach AI.

### Phase 16 — Live management dashboard

Prior UI review identified eight KPI groups: cash flow, payment method, POS discrepancy, center targets, current classes, capacity, absence follow-up and open tickets. Use shared snapshot with authorized scope, definition/date basis/freshness and source link. Do not treat unavailable provider/metric as zero; source data and refresh/SLA not approved yet. AI explains only authorized aggregates. Define counts and denominators before comparing centers.

### Phase 17 — Schedule conflict engine

Validate instructor, room, capacity, time, online-platform and relevant reservations. Critical conflict blocks; warning may allow explicitly authorized override with reason; alternatives and suggestions do not commit. Run checks during planning, editing, import, approval and atomic reservation commit; prevent race conditions. Use normalized time/calendar semantics, clear conflict reasons and deterministic solver contract. Rust candidate for computation, PostgreSQL authoritative reservation and transactions. Phase 2 depends on basic critical checks; full UI/optimization can mature later.

## Cross-domain concerns

Identity and authorization: Person ≠ Account ≠ Role ≠ Permission ≠ Scope ≠ Profile ≠ Session. Permissions enforced on actions, resources, fields, links, exports, subscriptions and background jobs. No trust in client-supplied actor or center. Least privilege, revocation, audit and data classification.

Data: scoped FK consistency, exact money, internal IDs vs leading-zero business codes, Persian/Arabic character normalization, UTC instants vs local dates, Solar Hijri calendar, localized digits/Rial/Toman; distinguish mutable config and historical policy snapshots. Financial corrections and academic revisions cannot destroy audit evidence. All provider unknown states remain explicit.

Operational requirements: test concurrency and retry behavior; establish backup/restore, error mapping, observability, SLA/SLO, retention, capacity and deployment policy from institutional needs. No production NFR values assumed.

## Main source tensions requiring owner resolution

Receiving center vs transfer of obligations, withdrawal percentage meaning, compensation formula, account activation vs outdated password SMS, secret storage encrypted vs hashed, class lifecycle and grading share, effective-dated policies, center scope and delegation, code uniqueness, discount stacking, role/field access, reminder wording, financial cutoffs, public verification, legacy migration and AI use-case approvals. See [requirements register](requirements-register.md) and [risk register](../progress/RISK_REGISTER.md).
