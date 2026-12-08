# MehrYar Phase 1 — logical relationships

The model is deliberately separated by domain. Full FK columns are in TABLES.md / phase1-schema.json; this overview omits subordinate relationships for readability.

```mermaid
erDiagram
    UNITS ||--o{ CENTERS : owns
    CENTERS ||--o{ BUILDINGS : has
    BUILDINGS ||--o{ CLASSROOMS : contains
    CENTERS ||--o{ TERMS : offers
    EDU_GROUPS ||--o{ COURSE_DEFINITIONS : categorizes
    COURSE_DEFINITIONS ||--o{ COURSES : instantiated_as
    TERMS ||--o{ COURSES : includes
    PERSONS ||--o| ACCOUNTS : identity
    PERSONS ||--o| INSTRUCTOR_PROFILES : teaches
    PERSONS ||--o| LEARNER_PROFILES : studies
    ACCOUNTS ||--o{ SCOPE_GRANTS : granted
    ROLES ||--o{ SCOPE_GRANTS : assigned
    ROLES ||--o{ ROLE_PERMISSIONS : contains
    PERMISSIONS ||--o{ ROLE_PERMISSIONS : maps
    COURSES ||--o{ COURSE_INSTRUCTORS : taught_by
    INSTRUCTOR_PROFILES ||--o{ COURSE_INSTRUCTORS : assigned
    COURSES ||--o{ ENROLLMENTS : registers
    LEARNER_PROFILES ||--o{ ENROLLMENTS : attends
    COURSES ||--o{ CLASS_SESSIONS : schedules
    CLASSROOMS |o--o{ CLASS_SESSIONS : hosts
    FORMS ||--o{ FORM_VERSIONS : versioned
    FORM_VERSIONS ||--o{ QUESTIONS : contains
    QUESTIONS ||--o{ ANSWER_OPTIONS : offers
    FORM_VERSIONS ||--o{ COURSE_SURVEY_ASSIGNMENTS : assigned
    COURSES ||--o{ COURSE_SURVEY_ASSIGNMENTS : surveyed
    COURSE_SURVEY_ASSIGNMENTS ||--o{ SURVEY_RESPONSES : receives
    SURVEY_RESPONSES ||--o{ SURVEY_ANSWERS : contains
    CENTERS ||--o{ BANK_ACCOUNTS : receives
    BANK_ACCOUNTS ||--o{ POS_TERMINALS : serves
    BANK_ACCOUNTS ||--o{ GATEWAY_CONFIGS : serves
    CENTERS ||--o{ CENTER_STOCK : holds
    BOOKS_LIST ||--o{ CENTER_STOCK : tracks
    CENTER_STOCK ||--o{ STOCK_MOVEMENTS : ledger
    CENTERS ||--o{ BOOK_REQUESTS : requests
    BOOK_REQUESTS ||--o{ REQUEST_LINES : contains
    CENTERS ||--o{ ALLOCATIONS : receives
    ALLOCATIONS ||--o{ ALLOCATION_LINES : contains
    CENTERS ||--o{ SALES : sells
    SALES ||--o{ SALE_LINES : contains
    SALE_LINES ||--o| RESERVATIONS : reserves
    CENTER_STOCK ||--o{ SALE_LINES : sources
    SALES ||--o{ PAYMENT_INTENTS : pays
    PAYMENT_INTENTS ||--o{ PAYMENT_EVENTS : records
    DISCOUNT_POLICIES ||--o{ DISCOUNT_POLICY_VERSIONS : versions
    DISCOUNT_POLICY_VERSIONS ||--o{ DISCOUNT_ASSIGNMENTS : assigns
    DISCOUNT_ASSIGNMENTS ||--o{ REDEMPTION_EVENTS : used
    SALES ||--o{ REDEMPTION_EVENTS : applies
    CENTERS ||--o{ CENTER_TARGETS : plans
    CENTER_TARGETS ||--o{ TARGET_BREAKDOWNS : splits
```

## Coverage mapping (storage only)

| # | Prototype page | Persistence anchor |
|---:|---|---|
| 1 | units | organization.units |
| 2 | centers | organization.centers |
| 3 | buildings | organization.buildings |
| 4 | classrooms | organization.classrooms, academic.classroom_availability_slots |
| 5 | bank_accounts | finance.bank_accounts, pos_terminals, gateway_configs; integration.secret_refs |
| 6 | edu_groups | catalog.edu_groups, integration.external_sync_jobs |
| 7 | terms | catalog.terms |
| 8 | education_defs | catalog.education_defs |
| 9 | grading_patterns | catalog.grading_patterns |
| 10 | edu_calendar | academic.course_definitions, courses, course_instructors, calendar_rules, calendar_rule_days, class_sessions, session_conflicts |
| 11 | job_defs | catalog.job_defs |
| 12 | acquaintance_defs | catalog.acquaintance_defs |
| 13 | employment_insurance | catalog.employment_insurance, finance.annual_compensation_rules, tax_brackets |
| 14 | certificate_types | catalog.certificate_types |
| 15 | objection_defs | catalog.objection_defs |
| 16 | instructors | people.persons, instructor_profiles, qualifications, instructor_bank_refs |
| 17 | applicant_approval | people.instructor_applications, application_decisions, conversion_events |
| 18 | placement_examiners | people.examiner_assignments |
| 19 | instructor_availability | academic.instructor_availability_slots |
| 20 | system_users | identity.accounts, scope_grants; people.persons |
| 21 | learners | people.learner_profiles, student_profiles |
| 22 | account_control | identity.account_states, activation_challenges, account_security_events, sessions |
| 23 | access_levels | identity.roles, permissions, role_permissions, scope_grants |
| 24 | learner_restrictions | people.restriction_categories, learner_restrictions, restriction_decisions |
| 25 | eval_forms | evaluation.forms, form_versions, questions, answer_options |
| 26 | instructor_eval_assign | evaluation.instructor_evaluation_assignments, instructor_evaluation_responses, instructor_evaluation_answers |
| 27 | course_survey | evaluation.course_survey_assignments, survey_responses, survey_answers; academic.enrollments |
| 28 | discount_types | finance.discount_policies, discount_policy_versions, discount_limits |
| 29 | discount_assign | finance.discount_assignments, discount_import_batches, redemption_events |
| 30 | course_reg_link | academic.registration_links, courses, enrollments |
| 31 | term_schedule_link | academic.term_schedule_links |
| 32 | center_vision | planning.center_targets, target_breakdowns |
| 33 | books_list | catalog.books_list |
| 34 | book_allocation | inventory.allocations, allocation_lines, center_stock, stock_movements |
| 35 | book_sales | inventory.sales, sale_lines, reservations, stock_movements; finance.payment_intents, payment_events |
| 36 | sales_management | inventory.sales, amendments; finance.payment_events; approved corrections only |
| 37 | sales_report | query sales, sale_lines, payment_intents, payment_events; reporting service pending |
| 38 | inventory_report | query center_stock, stock_movements; reporting service pending |
| 39 | book_requests | inventory.book_requests, request_lines, approval_decisions |

Cross-cutting: integration.outbox_messages, inbox_messages, idempotency_records, notification_jobs, external_sync_jobs, secret_refs and audit.events. No generic JSON draft persistence for new business records; integration payload is an event envelope, not a business table substitute.
