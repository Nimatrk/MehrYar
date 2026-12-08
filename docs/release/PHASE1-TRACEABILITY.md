# Phase 1 — 39-page release traceability and target database design

Source: uploaded archive `phase1.ts`, preserved in `source-menu-inventory.json`. Target entities for blocked services are proposed designs, **not created tables or approved domain contracts**. Existing and new service code is unverified at runtime.

| # | Page ID | Source mode | RC1 code | Existing / target database entities | Remaining release requirements |
|---:|---|---|---|---|---|
| 1 | `units` | real | Retained / hardened | organization.units | Existing typed CRUD; verify uniqueness, scope and concurrent updates. |
| 2 | `centers` | real | Retained / hardened | organization.centers → units | Existing typed CRUD; test unit access and deactivation dependencies. |
| 3 | `buildings` | real | Retained / hardened | organization.buildings → centers | Existing typed CRUD; maps/provider contract pending. |
| 4 | `classrooms` | real | Retained / hardened | organization.classrooms → buildings; proposed equipment and availability slots | Create/list only. Edit/deactivate needs OTP and notification policy. |
| 5 | `bank_accounts` | simulation | Disabled | finance.bank_accounts, pos_terminals, gateway_configs, secret_refs → centers | Provider contracts, bank identifier validation, encrypted fields, masking, credential lifecycle and center permissions. |
| 6 | `edu_groups` | draft | New relational candidate | catalog.edu_groups | Local catalog CRUD; LMS outbox/provider and retry contract pending. |
| 7 | `terms` | draft | New relational candidate | catalog.terms → centers; catalog.term_code_seq | Five-digit unique sequence, no reopening yet; confirm year and sequence scope. |
| 8 | `education_defs` | draft | New relational candidate | catalog.education_defs | Typed lookup per section; later education hierarchy and historical references require reconciliation. |
| 9 | `grading_patterns` | draft | New relational candidate | catalog.grading_patterns | Configuration only; ambiguous mid/final formula excluded; grade execution/versioning pending. |
| 10 | `edu_calendar` | simulation | Disabled | academic.calendar_rules, class_sessions, session_conflicts → courses, terms, centers | Course and instructor IDs, recurrence calendar, conflict rules and date conversion. |
| 11 | `job_defs` | draft | New relational candidate | catalog.job_defs | Typed lookup per section; historical references and effective dating pending. |
| 12 | `acquaintance_defs` | draft | New relational candidate | catalog.acquaintance_defs | Typed lookup per section. |
| 13 | `employment_insurance` | draft | New relational candidate | catalog.employment_insurance; proposed finance.annual_compensation_rules, tax_brackets | Seven reference sections only; annual payroll/tax rules blocked. |
| 14 | `certificate_types` | draft | New relational candidate | catalog.certificate_types | Typed lookup; actual issuance not included. |
| 15 | `objection_defs` | draft | New relational candidate | catalog.objection_defs | Typed lookup; objection workflow not included. |
| 16 | `instructors` | simulation | Disabled | people.persons, instructor_profiles, qualifications, instructor_bank_refs → persons | Identity deduplication, PII encryption, activation, qualifications, scoped access. |
| 17 | `applicant_approval` | simulation | Disabled | people.instructor_applications, application_decisions, conversion_events → persons | State transitions, authorized reviewer, duplicate conversion prevention. |
| 18 | `placement_examiners` | simulation | Disabled | people.examiner_assignments → persons, centers | Shared person identity and scoped assignment. |
| 19 | `instructor_availability` | simulation | Disabled | academic.instructor_availability_slots → instructor_profiles, centers | Calendar/overlap, approval, history. |
| 20 | `system_users` | simulation | Disabled | identity.accounts, account_states, scope_grants → persons, centers | Real IdP, account activation, revocation, role and scope design. |
| 21 | `learners` | simulation | Disabled | people.learner_profiles, student_profiles → persons | PII, identity linking, activation and education references. |
| 22 | `account_control` | simulation | Disabled | identity.activation_challenges, account_security_events, sessions → accounts | Secure one-time activation, recovery and session revocation. |
| 23 | `access_levels` | simulation | Disabled | identity.roles, permissions, role_permissions, scope_grants | Approved RBAC/ABAC matrix, delegation and revocation tests. |
| 24 | `learner_restrictions` | simulation | Disabled | people.restriction_categories, learner_restrictions, restriction_decisions → learners | Secondary approval, appeal and effective periods. |
| 25 | `eval_forms` | draft | Disabled | evaluation.forms, form_versions, questions, answer_options | Immutable versions, scoring validation and approved question model. |
| 26 | `instructor_eval_assign` | simulation | Disabled | evaluation.instructor_evaluation_assignments → form_versions, courses, instructors, centers | Real course/instructor references, assignment uniqueness. |
| 27 | `course_survey` | simulation | Disabled | evaluation.course_survey_assignments, survey_responses → course, form_version | Response privacy, version locking, assignment eligibility. |
| 28 | `discount_types` | draft | Disabled | finance.discount_policies, discount_policy_versions, discount_limits | Effective dates, money/percent, stacking and usage rules. |
| 29 | `discount_assign` | simulation | Disabled | finance.discount_assignments, discount_import_batches, redemption_events | Target identity, import preview, deduplication and redemption transaction. |
| 30 | `course_reg_link` | draft | Disabled | academic.registration_links → courses, centers, terms | Real course eligibility, secure destination and lifecycle. |
| 31 | `term_schedule_link` | draft | Disabled | academic.term_schedule_links → terms, centers | Published schedule and active registration route. |
| 32 | `center_vision` | draft | Disabled | planning.center_targets, target_breakdowns → centers, terms/years | Approve total/category reconciliation, period and delivery to inbox. |
| 33 | `books_list` | draft | New relational candidate | catalog.books_list → edu_groups | Typed book catalog, unique code, numeric prices; inventory not implied. |
| 34 | `book_allocation` | draft | Disabled | inventory.allocations, stock_movements, center_stock → books, centers | Atomic stock ledger, allocation approval, nonnegative invariant. |
| 35 | `book_sales` | simulation | Disabled | inventory.sales, sale_lines, reservations, stock_movements; finance.payment_intents | Payment confirmation, idempotency, same-center invariant, no overselling. |
| 36 | `sales_management` | simulation | Disabled | inventory.sales, sale_lines, amendments, refunds | Authorized amendments, inventory and payment reconciliation. |
| 37 | `sales_report` | report | Disabled | Reporting projection from sales, sale_lines, payments | Accurate financial reconciliation, scoped export, masked PII. |
| 38 | `inventory_report` | report | Disabled | Reporting projection from stock_movements and center_stock | Verified quantities and low-stock threshold. |
| 39 | `book_requests` | draft | Disabled | inventory.book_requests, request_lines, approval_decisions | Authorized approval to allocation, idempotency and audit. |
