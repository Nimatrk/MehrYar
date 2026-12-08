-- Run with psql as the migration owner after migrations on the dedicated database.
\set ON_ERROR_STOP on
\getenv runtime_password MEHRYAR_DB_APP_PASSWORD
BEGIN;
DO $$
BEGIN
    IF current_database() <> 'mehryar_crud_cloud' THEN
        RAISE EXCEPTION 'Expected the dedicated hosted CRUD database';
    END IF;
    IF NOT EXISTS (SELECT FROM pg_roles WHERE rolname = 'mehryar_app') THEN
        CREATE ROLE mehryar_app LOGIN;
    END IF;
    IF EXISTS (SELECT FROM pg_roles WHERE rolname = 'mehryar_app' AND
        (rolsuper OR rolcreaterole OR rolcreatedb OR rolreplication OR rolbypassrls))
        OR EXISTS (SELECT FROM pg_auth_members WHERE member = 'mehryar_app'::regrole)
        OR EXISTS (SELECT FROM pg_database WHERE datdba = 'mehryar_app'::regrole)
        OR EXISTS (SELECT FROM pg_namespace WHERE nspowner = 'mehryar_app'::regrole)
        OR EXISTS (SELECT FROM pg_class WHERE relowner = 'mehryar_app'::regrole) THEN
        RAISE EXCEPTION 'The dedicated application role already has administrative privileges or owns objects';
    END IF;
END $$;
ALTER ROLE mehryar_app PASSWORD :'runtime_password';
GRANT CONNECT ON DATABASE mehryar_crud_cloud TO mehryar_app;
GRANT USAGE ON SCHEMA organization, catalog, phase1_data, audit, people, identity, finance,
    academic, evaluation, inventory, integration, planning TO mehryar_app;
GRANT SELECT ON ALL TABLES IN SCHEMA organization, catalog, phase1_data, audit, people, identity,
    finance, academic, evaluation, inventory, integration, planning TO mehryar_app;
GRANT USAGE ON ALL SEQUENCES IN SCHEMA catalog TO mehryar_app;
GRANT INSERT, UPDATE, DELETE ON
    academic.calendar_rule_days,
    academic.calendar_rules,
    academic.classroom_availability_slots,
    academic.course_definitions,
    academic.course_instructors,
    academic.courses,
    academic.enrollments,
    academic.instructor_availability_slots,
    academic.registration_links,
    academic.term_schedule_links,
    evaluation.answer_options,
    evaluation.course_survey_assignments,
    evaluation.form_versions,
    evaluation.forms,
    evaluation.instructor_evaluation_answers,
    evaluation.instructor_evaluation_assignments,
    evaluation.instructor_evaluation_responses,
    evaluation.questions,
    evaluation.survey_answers,
    evaluation.survey_responses,
    finance.annual_compensation_rules,
    finance.discount_limits,
    finance.discount_policies,
    finance.discount_policy_versions,
    finance.gateway_configs,
    finance.pos_terminals,
    finance.tax_brackets,
    identity.accounts,
    identity.permissions,
    identity.role_permissions,
    identity.roles,
    identity.scope_grants,
    inventory.amendments,
    inventory.book_requests,
    inventory.center_stock,
    inventory.request_lines,
    people.examiner_assignments,
    people.instructor_applications,
    people.instructor_profiles,
    people.learner_profiles,
    people.learner_restrictions,
    people.persons,
    people.qualifications,
    people.restriction_categories,
    people.student_profiles,
    planning.center_targets,
    planning.target_breakdowns TO mehryar_app;
GRANT INSERT, UPDATE ON
    catalog.acquaintance_defs,
    catalog.books_list,
    catalog.certificate_types,
    catalog.edu_groups,
    catalog.education_defs,
    catalog.employment_insurance,
    catalog.grading_patterns,
    catalog.job_defs,
    catalog.objection_defs,
    catalog.terms,
    organization.buildings,
    organization.centers,
    organization.classrooms,
    organization.units TO mehryar_app;
GRANT INSERT ON
    academic.class_sessions,
    audit.events,
    finance.bank_accounts,
    finance.discount_assignments,
    identity.account_states,
    identity.sessions,
    integration.idempotency_records,
    inventory.allocation_lines,
    inventory.allocations,
    inventory.approval_decisions,
    inventory.sale_lines,
    inventory.sales,
    inventory.stock_movements,
    people.application_decisions,
    people.conversion_events TO mehryar_app;
GRANT UPDATE ON
    identity.sessions,
    identity.accounts,
    inventory.book_requests,
    inventory.sales,
    people.instructor_applications,
    finance.discount_assignments,
    planning.center_targets,
    evaluation.form_versions TO mehryar_app;
COMMIT;
