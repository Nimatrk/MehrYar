# Table-level CRUD coverage

Source registrations only; no runtime acceptance is claimed. Dedicated delete means archive/deactivate rather than physical deletion. Generic CRUD may be restricted to initial/draft states and unchanged parents. Read-only means generic writes are unavailable; selected pre-existing commands remain available.

| Table | Record interface | Guard |
|---|---|---|
| `people.persons` | CRUD, guarded where applicable | See server validation |
| `identity.accounts` | CRUD, guarded where applicable | Status = pending |
| `identity.roles` | CRUD, guarded where applicable | See server validation |
| `identity.permissions` | CRUD, guarded where applicable | See server validation |
| `identity.role_permissions` | CRUD, guarded where applicable | See server validation |
| `identity.scope_grants` | CRUD, guarded where applicable | RevokedAt = @null |
| `identity.account_states` | Read only / existing commands | See server validation |
| `identity.activation_challenges` | Read only / existing commands | See server validation |
| `identity.sessions` | Read only / existing commands | See server validation |
| `identity.account_security_events` | Read only / existing commands | See server validation |
| `integration.secret_refs` | Read only / existing commands | See server validation |
| `finance.bank_accounts` | Read only / existing commands | See server validation |
| `finance.pos_terminals` | CRUD, guarded where applicable | See server validation |
| `finance.gateway_configs` | CRUD, guarded where applicable | See server validation |
| `finance.annual_compensation_rules` | CRUD, guarded where applicable | Status = draft |
| `finance.tax_brackets` | CRUD, guarded where applicable | See server validation |
| `people.instructor_profiles` | CRUD, guarded where applicable | Status = pending |
| `people.qualifications` | CRUD, guarded where applicable | See server validation |
| `people.instructor_bank_refs` | Read only / existing commands | See server validation |
| `people.instructor_applications` | CRUD, guarded where applicable | Status = pending |
| `people.application_decisions` | Read only / existing commands | See server validation |
| `people.conversion_events` | Read only / existing commands | See server validation |
| `people.examiner_assignments` | CRUD, guarded where applicable | See server validation |
| `people.learner_profiles` | CRUD, guarded where applicable | Status = pending |
| `people.student_profiles` | CRUD, guarded where applicable | See server validation |
| `people.restriction_categories` | CRUD, guarded where applicable | See server validation |
| `people.learner_restrictions` | CRUD, guarded where applicable | Status = pending |
| `people.restriction_decisions` | Read only / existing commands | See server validation |
| `academic.course_definitions` | CRUD, guarded where applicable | See server validation |
| `academic.courses` | CRUD, guarded where applicable | Status = draft |
| `academic.course_instructors` | CRUD, guarded where applicable | See server validation |
| `academic.enrollments` | CRUD, guarded where applicable | Status = pending |
| `academic.calendar_rules` | CRUD, guarded where applicable | See server validation |
| `academic.calendar_rule_days` | CRUD, guarded where applicable | See server validation |
| `academic.class_sessions` | Read only / existing commands | See server validation |
| `academic.session_conflicts` | Read only / existing commands | See server validation |
| `academic.instructor_availability_slots` | CRUD, guarded where applicable | Status = pending |
| `academic.classroom_availability_slots` | CRUD, guarded where applicable | See server validation |
| `academic.registration_links` | CRUD, guarded where applicable | PublishedAt = @null |
| `academic.term_schedule_links` | CRUD, guarded where applicable | PublishedAt = @null |
| `evaluation.forms` | CRUD, guarded where applicable | See server validation |
| `evaluation.form_versions` | CRUD, guarded where applicable | Status = draft |
| `evaluation.questions` | CRUD, guarded where applicable | See server validation |
| `evaluation.answer_options` | CRUD, guarded where applicable | See server validation |
| `evaluation.instructor_evaluation_assignments` | CRUD, guarded where applicable | See server validation |
| `evaluation.course_survey_assignments` | CRUD, guarded where applicable | See server validation |
| `evaluation.survey_responses` | CRUD, guarded where applicable | SubmittedAt = @null |
| `evaluation.survey_answers` | CRUD, guarded where applicable | See server validation |
| `evaluation.instructor_evaluation_responses` | CRUD, guarded where applicable | SubmittedAt = @null |
| `evaluation.instructor_evaluation_answers` | CRUD, guarded where applicable | See server validation |
| `finance.discount_policies` | CRUD, guarded where applicable | See server validation |
| `finance.discount_policy_versions` | CRUD, guarded where applicable | See server validation |
| `finance.discount_limits` | CRUD, guarded where applicable | See server validation |
| `finance.discount_import_batches` | Read only / existing commands | See server validation |
| `finance.discount_assignments` | Read only / existing commands | See server validation |
| `planning.center_targets` | CRUD, guarded where applicable | Status = draft |
| `planning.target_breakdowns` | CRUD, guarded where applicable | See server validation |
| `inventory.center_stock` | CRUD, guarded where applicable | See server validation |
| `inventory.book_requests` | CRUD, guarded where applicable | Status = draft |
| `inventory.request_lines` | CRUD, guarded where applicable | See server validation |
| `inventory.approval_decisions` | Read only / existing commands | See server validation |
| `inventory.allocations` | Read only / existing commands | See server validation |
| `inventory.allocation_lines` | Read only / existing commands | See server validation |
| `inventory.sales` | Read only / existing commands | See server validation |
| `inventory.sale_lines` | Read only / existing commands | See server validation |
| `inventory.reservations` | Read only / existing commands | See server validation |
| `finance.payment_intents` | Read only / existing commands | See server validation |
| `finance.payment_events` | Read only / existing commands | See server validation |
| `finance.redemption_events` | Read only / existing commands | See server validation |
| `inventory.amendments` | CRUD, guarded where applicable | Status = pending |
| `inventory.stock_movements` | Read only / existing commands | See server validation |
| `integration.outbox_messages` | Read only / existing commands | See server validation |
| `integration.inbox_messages` | Read only / existing commands | See server validation |
| `integration.idempotency_records` | Read only / existing commands | See server validation |
| `integration.notification_jobs` | Read only / existing commands | See server validation |
| `integration.external_sync_jobs` | Read only / existing commands | See server validation |
| `organization.units` | Dedicated CRUD / archive | See server validation |
| `organization.centers` | Dedicated CRUD / archive | See server validation |
| `organization.buildings` | Dedicated CRUD / archive | See server validation |
| `organization.classrooms` | Dedicated CRUD / archive | See server validation |
| `catalog.edu_groups` | Dedicated CRUD / archive | See server validation |
| `catalog.terms` | Dedicated CRUD / archive | See server validation |
| `catalog.education_defs` | Dedicated CRUD / archive | See server validation |
| `catalog.grading_patterns` | Dedicated CRUD / archive | See server validation |
| `catalog.job_defs` | Dedicated CRUD / archive | See server validation |
| `catalog.acquaintance_defs` | Dedicated CRUD / archive | See server validation |
| `catalog.employment_insurance` | Dedicated CRUD / archive | See server validation |
| `catalog.books_list` | Dedicated CRUD / archive | See server validation |
| `catalog.certificate_types` | Dedicated CRUD / archive | See server validation |
| `catalog.objection_defs` | Dedicated CRUD / archive | See server validation |
| `audit.events` | Read only / existing commands | See server validation |
