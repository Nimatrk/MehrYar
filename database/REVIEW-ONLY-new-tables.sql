-- REVIEW ONLY: new tables; requires existing RC1 organization, catalog and audit schemas.
-- Use EF Core migrations as the sole authoritative provisioning path. Do not apply this separately.
BEGIN;
CREATE SCHEMA IF NOT EXISTS academic;
CREATE SCHEMA IF NOT EXISTS evaluation;
CREATE SCHEMA IF NOT EXISTS finance;
CREATE SCHEMA IF NOT EXISTS identity;
CREATE SCHEMA IF NOT EXISTS integration;
CREATE SCHEMA IF NOT EXISTS inventory;
CREATE SCHEMA IF NOT EXISTS people;
CREATE SCHEMA IF NOT EXISTS planning;
CREATE TABLE people.persons (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "national_id_digest" bytea,
    "national_id_ciphertext" bytea,
    "full_name" varchar(200) NOT NULL,
    "father_name" varchar(150),
    "mobile_ciphertext" bytea,
    "email_ciphertext" bytea,
    "birth_date_ciphertext" bytea,
    "gender" varchar(32),
    "marital_status" varchar(32),
    "is_active" boolean NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("national_id_digest"),
    CONSTRAINT ck_persons_1 CHECK (length(national_id_digest) = 32)
);
CREATE TABLE identity.accounts (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "person_id" uuid NOT NULL,
    "issuer" varchar(300) NOT NULL,
    "subject" varchar(300) NOT NULL,
    "status" varchar(24) NOT NULL,
    "last_login_at" timestamp with time zone,
    "revoked_at" timestamp with time zone,
    PRIMARY KEY (id),
    UNIQUE ("issuer", "subject"),
    UNIQUE ("person_id"),
    CONSTRAINT ck_accounts_1 CHECK (status IN ('pending','active','suspended','revoked'))
);
CREATE TABLE identity.roles (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "code" varchar(80) NOT NULL,
    "name" varchar(150) NOT NULL,
    "description" varchar(1000),
    "is_active" boolean NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("code")
);
CREATE TABLE identity.permissions (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "code" varchar(150) NOT NULL,
    "description" varchar(1000),
    PRIMARY KEY (id),
    UNIQUE ("code")
);
CREATE TABLE identity.role_permissions (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "role_id" uuid NOT NULL,
    "permission_id" uuid NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("role_id", "permission_id")
);
CREATE TABLE identity.scope_grants (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "account_id" uuid NOT NULL,
    "role_id" uuid NOT NULL,
    "unit_id" uuid,
    "center_id" uuid,
    "granted_by" uuid NOT NULL,
    "valid_from" timestamp with time zone NOT NULL,
    "valid_until" timestamp with time zone,
    "revoked_at" timestamp with time zone,
    PRIMARY KEY (id),
    CONSTRAINT ck_scope_grants_1 CHECK (NOT (unit_id IS NOT NULL AND center_id IS NOT NULL)),
    CONSTRAINT ck_scope_grants_2 CHECK (valid_until IS NULL OR valid_until > valid_from)
);
CREATE TABLE identity.account_states (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "account_id" uuid NOT NULL,
    "actor_id" uuid NOT NULL,
    "previous_status" varchar(24) NOT NULL,
    "new_status" varchar(24) NOT NULL,
    "reason" varchar(1000) NOT NULL,
    PRIMARY KEY (id),
    CONSTRAINT ck_account_states_1 CHECK (new_status IN ('pending','active','suspended','revoked'))
);
CREATE TABLE identity.activation_challenges (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "account_id" uuid NOT NULL,
    "purpose" varchar(40) NOT NULL,
    "token_digest" bytea NOT NULL,
    "expires_at" timestamp with time zone NOT NULL,
    "consumed_at" timestamp with time zone,
    "attempt_count" integer NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("token_digest"),
    CONSTRAINT ck_activation_challenges_1 CHECK (length(token_digest) = 32),
    CONSTRAINT ck_activation_challenges_2 CHECK (expires_at > created_at_utc),
    CONSTRAINT ck_activation_challenges_3 CHECK (attempt_count >= 0)
);
CREATE TABLE identity.sessions (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "account_id" uuid NOT NULL,
    "session_digest" bytea NOT NULL,
    "expires_at" timestamp with time zone NOT NULL,
    "revoked_at" timestamp with time zone,
    PRIMARY KEY (id),
    UNIQUE ("session_digest"),
    CONSTRAINT ck_sessions_1 CHECK (length(session_digest) = 32),
    CONSTRAINT ck_sessions_2 CHECK (expires_at > created_at_utc)
);
CREATE TABLE identity.account_security_events (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "account_id" uuid,
    "event_type" varchar(80) NOT NULL,
    "correlation_id" varchar(100) NOT NULL,
    "outcome" varchar(30) NOT NULL,
    PRIMARY KEY (id)
);
CREATE TABLE integration.secret_refs (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "provider" varchar(80) NOT NULL,
    "secret_locator" varchar(400) NOT NULL,
    "version" varchar(80),
    "revoked_at" timestamp with time zone,
    PRIMARY KEY (id),
    UNIQUE ("provider", "secret_locator")
);
CREATE TABLE finance.bank_accounts (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "center_id" uuid NOT NULL,
    "account_type" varchar(50) NOT NULL,
    "usage" varchar(80) NOT NULL,
    "iban_ciphertext" bytea NOT NULL,
    "iban_digest" bytea NOT NULL,
    "account_number_ciphertext" bytea,
    "card_number_ciphertext" bytea,
    "bank_name" varchar(150),
    "branch" varchar(150),
    "is_active" boolean NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("center_id", "iban_digest"),
    CONSTRAINT ck_bank_accounts_1 CHECK (length(iban_digest) = 32)
);
CREATE TABLE finance.pos_terminals (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "bank_account_id" uuid NOT NULL,
    "provider" varchar(80) NOT NULL,
    "terminal_code" varchar(100) NOT NULL,
    "serial_number" varchar(100),
    "connection_type" varchar(40),
    "is_active" boolean NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("provider", "terminal_code")
);
CREATE TABLE finance.gateway_configs (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "bank_account_id" uuid NOT NULL,
    "provider" varchar(80) NOT NULL,
    "merchant_code" varchar(150) NOT NULL,
    "secret_ref_id" uuid NOT NULL,
    "is_active" boolean NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("provider", "merchant_code")
);
CREATE TABLE finance.annual_compensation_rules (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "year" integer NOT NULL,
    "monthly_salary" numeric(19,4) NOT NULL,
    "tax_exemption" numeric(19,4) NOT NULL,
    "currency" varchar(3) NOT NULL,
    "status" varchar(20) NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("year", "currency"),
    CONSTRAINT ck_annual_compensation_rules_1 CHECK (year > 0),
    CONSTRAINT ck_annual_compensation_rules_2 CHECK (monthly_salary >= 0),
    CONSTRAINT ck_annual_compensation_rules_3 CHECK (tax_exemption >= 0)
);
CREATE TABLE finance.tax_brackets (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "rule_id" uuid NOT NULL,
    "lower_bound" numeric(19,4) NOT NULL,
    "upper_bound" numeric(19,4),
    "rate" numeric(19,4) NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("rule_id", "lower_bound"),
    CONSTRAINT ck_tax_brackets_1 CHECK (lower_bound >= 0),
    CONSTRAINT ck_tax_brackets_2 CHECK (upper_bound IS NULL OR upper_bound > lower_bound),
    CONSTRAINT ck_tax_brackets_3 CHECK (rate BETWEEN 0 AND 100)
);
CREATE TABLE people.instructor_profiles (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "person_id" uuid NOT NULL,
    "education_id" uuid,
    "major" varchar(200),
    "university" varchar(200),
    "english_level" varchar(80),
    "job_id" uuid,
    "employment_status_id" uuid,
    "computer_level_id" uuid,
    "financial_file_status" varchar(40),
    "start_date" date,
    "website" varchar(500),
    "skills" varchar(2000),
    "status" varchar(24) NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("person_id"),
    CONSTRAINT ck_instructor_profiles_1 CHECK (status IN ('pending','active','inactive'))
);
CREATE TABLE people.qualifications (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "instructor_id" uuid NOT NULL,
    "education_id" uuid,
    "title" varchar(200) NOT NULL,
    "issuer" varchar(200),
    "issued_on" date,
    "evidence_ref" varchar(400),
    PRIMARY KEY (id)
);
CREATE TABLE people.instructor_bank_refs (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "instructor_id" uuid NOT NULL,
    "iban_ciphertext" bytea NOT NULL,
    "iban_digest" bytea NOT NULL,
    "card_ciphertext" bytea,
    "bank_name" varchar(150),
    "is_active" boolean NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("instructor_id", "iban_digest"),
    CONSTRAINT ck_instructor_bank_refs_1 CHECK (length(iban_digest) = 32)
);
CREATE TABLE people.instructor_applications (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "person_id" uuid NOT NULL,
    "center_id" uuid NOT NULL,
    "submitted_at" timestamp with time zone NOT NULL,
    "status" varchar(24) NOT NULL,
    "note" varchar(2000),
    PRIMARY KEY (id),
    CONSTRAINT ck_instructor_applications_1 CHECK (status IN ('pending','approved','rejected','withdrawn'))
);
CREATE TABLE people.application_decisions (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "application_id" uuid NOT NULL,
    "reviewer_id" uuid NOT NULL,
    "decision" varchar(24) NOT NULL,
    "note" varchar(2000),
    PRIMARY KEY (id),
    CONSTRAINT ck_application_decisions_1 CHECK (decision IN ('approved','rejected','returned'))
);
CREATE TABLE people.conversion_events (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "application_id" uuid NOT NULL,
    "instructor_id" uuid NOT NULL,
    "actor_id" uuid NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("application_id")
);
CREATE TABLE people.examiner_assignments (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "person_id" uuid NOT NULL,
    "center_id" uuid NOT NULL,
    "specialty" varchar(200) NOT NULL,
    "valid_from" date NOT NULL,
    "valid_until" date,
    PRIMARY KEY (id),
    UNIQUE ("person_id", "center_id", "specialty", "valid_from"),
    CONSTRAINT ck_examiner_assignments_1 CHECK (valid_until IS NULL OR valid_until >= valid_from)
);
CREATE TABLE people.learner_profiles (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "person_id" uuid NOT NULL,
    "education_id" uuid,
    "status" varchar(24) NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("person_id"),
    CONSTRAINT ck_learner_profiles_1 CHECK (status IN ('pending','active','inactive'))
);
CREATE TABLE people.student_profiles (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "learner_id" uuid NOT NULL,
    "student_code_ciphertext" bytea,
    "university" varchar(200) NOT NULL,
    "major" varchar(200),
    PRIMARY KEY (id),
    UNIQUE ("learner_id")
);
CREATE TABLE people.restriction_categories (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "code" varchar(80) NOT NULL,
    "name" varchar(200) NOT NULL,
    "description" varchar(1000),
    "is_active" boolean NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("code")
);
CREATE TABLE people.learner_restrictions (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "learner_id" uuid NOT NULL,
    "category_id" uuid NOT NULL,
    "requested_by" uuid NOT NULL,
    "reason" varchar(2000) NOT NULL,
    "status" varchar(24) NOT NULL,
    "valid_from" timestamp with time zone NOT NULL,
    "valid_until" timestamp with time zone,
    PRIMARY KEY (id),
    CONSTRAINT ck_learner_restrictions_1 CHECK (status IN ('pending','active','rejected','revoked')),
    CONSTRAINT ck_learner_restrictions_2 CHECK (valid_until IS NULL OR valid_until > valid_from)
);
CREATE TABLE people.restriction_decisions (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "restriction_id" uuid NOT NULL,
    "reviewer_id" uuid NOT NULL,
    "decision" varchar(24) NOT NULL,
    "reason" varchar(2000),
    PRIMARY KEY (id),
    CONSTRAINT ck_restriction_decisions_1 CHECK (decision IN ('approved','rejected','revoked'))
);
CREATE TABLE academic.course_definitions (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "edu_group_id" uuid NOT NULL,
    "code" varchar(80) NOT NULL,
    "title" varchar(200) NOT NULL,
    "grading_pattern_id" uuid,
    "is_active" boolean NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("code")
);
CREATE TABLE academic.courses (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "definition_id" uuid NOT NULL,
    "term_id" uuid NOT NULL,
    "code" varchar(80) NOT NULL,
    "capacity" integer NOT NULL,
    "status" varchar(24) NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("term_id", "code"),
    CONSTRAINT ck_courses_1 CHECK (capacity > 0),
    CONSTRAINT ck_courses_2 CHECK (status IN ('draft','published','confirmed','closed','cancelled'))
);
CREATE TABLE academic.course_instructors (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "course_id" uuid NOT NULL,
    "instructor_id" uuid NOT NULL,
    "role" varchar(40) NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("course_id", "instructor_id")
);
CREATE TABLE academic.enrollments (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "course_id" uuid NOT NULL,
    "learner_id" uuid NOT NULL,
    "status" varchar(24) NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("course_id", "learner_id"),
    CONSTRAINT ck_enrollments_1 CHECK (status IN ('pending','registered','withdrawn','completed'))
);
CREATE TABLE academic.calendar_rules (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "course_id" uuid NOT NULL,
    "start_date" date NOT NULL,
    "session_count" integer NOT NULL,
    "include_fridays" boolean NOT NULL,
    "timezone" varchar(80) NOT NULL,
    PRIMARY KEY (id),
    CONSTRAINT ck_calendar_rules_1 CHECK (session_count > 0)
);
CREATE TABLE academic.calendar_rule_days (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "rule_id" uuid NOT NULL,
    "day_of_week" integer NOT NULL,
    "start_minute" integer NOT NULL,
    "duration_minutes" integer NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("rule_id", "day_of_week", "start_minute"),
    CONSTRAINT ck_calendar_rule_days_1 CHECK (day_of_week BETWEEN 0 AND 6),
    CONSTRAINT ck_calendar_rule_days_2 CHECK (start_minute BETWEEN 0 AND 1439),
    CONSTRAINT ck_calendar_rule_days_3 CHECK (duration_minutes > 0),
    CONSTRAINT ck_calendar_rule_days_4 CHECK (start_minute + duration_minutes <= 1440)
);
CREATE TABLE academic.class_sessions (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "course_id" uuid NOT NULL,
    "classroom_id" uuid,
    "instructor_id" uuid NOT NULL,
    "starts_at" timestamp with time zone NOT NULL,
    "ends_at" timestamp with time zone NOT NULL,
    "status" varchar(24) NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("course_id", "starts_at"),
    CONSTRAINT ck_class_sessions_1 CHECK (ends_at > starts_at),
    CONSTRAINT ck_class_sessions_2 CHECK (status IN ('scheduled','held','cancelled'))
);
CREATE TABLE academic.session_conflicts (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "session_id" uuid NOT NULL,
    "conflicting_session_id" uuid NOT NULL,
    "conflict_type" varchar(40) NOT NULL,
    "status" varchar(24) NOT NULL,
    "resolved_by" uuid,
    "reason" varchar(1000),
    PRIMARY KEY (id),
    UNIQUE ("session_id", "conflicting_session_id", "conflict_type"),
    CONSTRAINT ck_session_conflicts_1 CHECK (session_id <> conflicting_session_id)
);
CREATE TABLE academic.instructor_availability_slots (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "instructor_id" uuid NOT NULL,
    "center_id" uuid NOT NULL,
    "starts_at" timestamp with time zone NOT NULL,
    "ends_at" timestamp with time zone NOT NULL,
    "status" varchar(24) NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("instructor_id", "center_id", "starts_at"),
    CONSTRAINT ck_instructor_availability_slots_1 CHECK (ends_at > starts_at)
);
CREATE TABLE academic.classroom_availability_slots (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "classroom_id" uuid NOT NULL,
    "starts_at" timestamp with time zone NOT NULL,
    "ends_at" timestamp with time zone NOT NULL,
    "available" boolean NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("classroom_id", "starts_at"),
    CONSTRAINT ck_classroom_availability_slots_1 CHECK (ends_at > starts_at)
);
CREATE TABLE academic.registration_links (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "course_id" uuid NOT NULL,
    "slug" varchar(120) NOT NULL,
    "expires_at" timestamp with time zone,
    "revoked_at" timestamp with time zone,
    "published_at" timestamp with time zone,
    PRIMARY KEY (id),
    UNIQUE ("slug")
);
CREATE TABLE academic.term_schedule_links (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "term_id" uuid NOT NULL,
    "slug" varchar(120) NOT NULL,
    "published_at" timestamp with time zone,
    "revoked_at" timestamp with time zone,
    PRIMARY KEY (id),
    UNIQUE ("slug")
);
CREATE TABLE evaluation.forms (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "code" varchar(80) NOT NULL,
    "name" varchar(200) NOT NULL,
    "form_type" varchar(40) NOT NULL,
    "is_active" boolean NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("code")
);
CREATE TABLE evaluation.form_versions (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "form_id" uuid NOT NULL,
    "version_number" integer NOT NULL,
    "max_score" numeric(19,4) NOT NULL,
    "min_pass" numeric(19,4) NOT NULL,
    "status" varchar(24) NOT NULL,
    "published_at" timestamp with time zone,
    PRIMARY KEY (id),
    UNIQUE ("form_id", "version_number"),
    CONSTRAINT ck_form_versions_1 CHECK (version_number > 0),
    CONSTRAINT ck_form_versions_2 CHECK (max_score > 0),
    CONSTRAINT ck_form_versions_3 CHECK (min_pass BETWEEN 0 AND max_score),
    CONSTRAINT ck_form_versions_4 CHECK (status IN ('draft','published','retired'))
);
CREATE TABLE evaluation.questions (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "form_version_id" uuid NOT NULL,
    "position" integer NOT NULL,
    "prompt" varchar(2000) NOT NULL,
    "question_type" varchar(40) NOT NULL,
    "weight" numeric(19,4) NOT NULL,
    "required" boolean NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("form_version_id", "position"),
    UNIQUE ("id", "form_version_id"),
    CONSTRAINT ck_questions_1 CHECK (position > 0),
    CONSTRAINT ck_questions_2 CHECK (weight >= 0)
);
CREATE TABLE evaluation.answer_options (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "question_id" uuid NOT NULL,
    "position" integer NOT NULL,
    "label" varchar(1000) NOT NULL,
    "score" numeric(19,4) NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("question_id", "position"),
    UNIQUE ("id", "question_id"),
    CONSTRAINT ck_answer_options_1 CHECK (position > 0),
    CONSTRAINT ck_answer_options_2 CHECK (score >= 0)
);
CREATE TABLE evaluation.instructor_evaluation_assignments (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "form_version_id" uuid NOT NULL,
    "course_id" uuid NOT NULL,
    "instructor_id" uuid NOT NULL,
    "assigned_by" uuid NOT NULL,
    "opens_at" timestamp with time zone NOT NULL,
    "closes_at" timestamp with time zone NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("form_version_id", "course_id", "instructor_id"),
    UNIQUE ("id", "form_version_id"),
    CONSTRAINT ck_instructor_evaluation_assignments_1 CHECK (closes_at > opens_at)
);
CREATE TABLE evaluation.course_survey_assignments (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "form_version_id" uuid NOT NULL,
    "course_id" uuid NOT NULL,
    "assigned_by" uuid NOT NULL,
    "opens_at" timestamp with time zone NOT NULL,
    "closes_at" timestamp with time zone NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("form_version_id", "course_id"),
    UNIQUE ("id", "form_version_id"),
    UNIQUE ("id", "course_id"),
    CONSTRAINT ck_course_survey_assignments_1 CHECK (closes_at > opens_at)
);
CREATE TABLE evaluation.survey_responses (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "assignment_id" uuid NOT NULL,
    "form_version_id" uuid NOT NULL,
    "course_id" uuid NOT NULL,
    "learner_id" uuid NOT NULL,
    "submitted_at" timestamp with time zone,
    PRIMARY KEY (id),
    UNIQUE ("assignment_id", "learner_id"),
    UNIQUE ("id", "form_version_id")
);
CREATE TABLE evaluation.survey_answers (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "response_id" uuid NOT NULL,
    "form_version_id" uuid NOT NULL,
    "question_id" uuid NOT NULL,
    "option_id" uuid,
    "text_answer" varchar(4000),
    "numeric_answer" numeric(19,4),
    PRIMARY KEY (id),
    UNIQUE ("response_id", "question_id"),
    CONSTRAINT ck_survey_answers_1 CHECK (num_nonnulls(option_id,text_answer,numeric_answer) = 1)
);
CREATE TABLE evaluation.instructor_evaluation_responses (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "assignment_id" uuid NOT NULL,
    "form_version_id" uuid NOT NULL,
    "evaluator_id" uuid NOT NULL,
    "submitted_at" timestamp with time zone,
    "total_score" numeric(19,4),
    PRIMARY KEY (id),
    UNIQUE ("assignment_id", "evaluator_id"),
    UNIQUE ("id", "form_version_id"),
    CONSTRAINT ck_instructor_evaluation_responses_1 CHECK (total_score IS NULL OR total_score >= 0)
);
CREATE TABLE evaluation.instructor_evaluation_answers (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "response_id" uuid NOT NULL,
    "form_version_id" uuid NOT NULL,
    "question_id" uuid NOT NULL,
    "option_id" uuid,
    "text_answer" varchar(4000),
    "numeric_answer" numeric(19,4),
    PRIMARY KEY (id),
    UNIQUE ("response_id", "question_id"),
    CONSTRAINT ck_instructor_evaluation_answers_1 CHECK (num_nonnulls(option_id,text_answer,numeric_answer) = 1)
);
CREATE TABLE finance.discount_policies (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "code" varchar(80) NOT NULL,
    "name" varchar(200) NOT NULL,
    "is_active" boolean NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("code")
);
CREATE TABLE finance.discount_policy_versions (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "policy_id" uuid NOT NULL,
    "version_number" integer NOT NULL,
    "discount_type" varchar(24) NOT NULL,
    "general_value" numeric(19,4) NOT NULL,
    "special_value" numeric(19,4),
    "currency" varchar(3),
    "stackable" boolean NOT NULL,
    "starts_at" timestamp with time zone,
    "ends_at" timestamp with time zone,
    PRIMARY KEY (id),
    UNIQUE ("policy_id", "version_number"),
    CONSTRAINT ck_discount_policy_versions_1 CHECK (version_number > 0),
    CONSTRAINT ck_discount_policy_versions_2 CHECK (general_value >= 0),
    CONSTRAINT ck_discount_policy_versions_3 CHECK (special_value IS NULL OR special_value >= 0),
    CONSTRAINT ck_discount_policy_versions_4 CHECK (discount_type IN ('fixed','percent')),
    CONSTRAINT ck_discount_policy_versions_5 CHECK (discount_type <> 'percent' OR (general_value <= 100 AND (special_value IS NULL OR special_value <= 100))),
    CONSTRAINT ck_discount_policy_versions_6 CHECK (discount_type <> 'fixed' OR currency IS NOT NULL),
    CONSTRAINT ck_discount_policy_versions_7 CHECK (ends_at IS NULL OR starts_at IS NULL OR ends_at > starts_at)
);
CREATE TABLE finance.discount_limits (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "version_id" uuid NOT NULL,
    "total_uses" integer,
    "per_person_uses" integer,
    PRIMARY KEY (id),
    UNIQUE ("version_id"),
    CONSTRAINT ck_discount_limits_1 CHECK (total_uses IS NULL OR total_uses > 0),
    CONSTRAINT ck_discount_limits_2 CHECK (per_person_uses IS NULL OR per_person_uses > 0)
);
CREATE TABLE finance.discount_import_batches (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "version_id" uuid NOT NULL,
    "requested_by" uuid NOT NULL,
    "source_digest" bytea NOT NULL,
    "status" varchar(24) NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("version_id", "source_digest"),
    UNIQUE ("id", "version_id"),
    CONSTRAINT ck_discount_import_batches_1 CHECK (length(source_digest) = 32)
);
CREATE TABLE finance.discount_assignments (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "version_id" uuid NOT NULL,
    "learner_id" uuid NOT NULL,
    "import_batch_id" uuid,
    "assigned_by" uuid NOT NULL,
    "revoked_at" timestamp with time zone,
    PRIMARY KEY (id),
    UNIQUE ("version_id", "learner_id")
);
CREATE TABLE planning.center_targets (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "center_id" uuid NOT NULL,
    "year" integer NOT NULL,
    "name" varchar(200) NOT NULL,
    "target_total" integer NOT NULL,
    "student_growth_pct" numeric(19,4) NOT NULL,
    "income_growth_pct" numeric(19,4) NOT NULL,
    "status" varchar(24) NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("center_id", "year", "name"),
    CONSTRAINT ck_center_targets_1 CHECK (year > 0),
    CONSTRAINT ck_center_targets_2 CHECK (target_total >= 0)
);
CREATE TABLE planning.target_breakdowns (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "target_id" uuid NOT NULL,
    "education_type" varchar(40) NOT NULL,
    "contract_type" varchar(40) NOT NULL,
    "delivery_type" varchar(40) NOT NULL,
    "target_count" integer NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("target_id", "education_type", "contract_type", "delivery_type"),
    CONSTRAINT ck_target_breakdowns_1 CHECK (target_count >= 0)
);
CREATE TABLE inventory.center_stock (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "center_id" uuid NOT NULL,
    "book_id" uuid NOT NULL,
    "on_hand" integer NOT NULL,
    "reserved" integer NOT NULL,
    "reorder_level" integer NOT NULL,
    "version" uuid NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("center_id", "book_id"),
    UNIQUE ("id", "center_id", "book_id"),
    CONSTRAINT ck_center_stock_1 CHECK (on_hand >= 0),
    CONSTRAINT ck_center_stock_2 CHECK (reserved >= 0),
    CONSTRAINT ck_center_stock_3 CHECK (reserved <= on_hand),
    CONSTRAINT ck_center_stock_4 CHECK (reorder_level >= 0)
);
CREATE TABLE inventory.book_requests (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "center_id" uuid NOT NULL,
    "requested_by" uuid NOT NULL,
    "note" varchar(2000),
    "status" varchar(24) NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("id", "center_id"),
    CONSTRAINT ck_book_requests_1 CHECK (status IN ('draft','submitted','approved','rejected','fulfilled','cancelled'))
);
CREATE TABLE inventory.request_lines (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "request_id" uuid NOT NULL,
    "book_id" uuid NOT NULL,
    "quantity" integer NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("request_id", "book_id"),
    CONSTRAINT ck_request_lines_1 CHECK (quantity > 0)
);
CREATE TABLE inventory.approval_decisions (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "request_id" uuid NOT NULL,
    "reviewer_id" uuid NOT NULL,
    "decision" varchar(24) NOT NULL,
    "reason" varchar(1000),
    PRIMARY KEY (id),
    CONSTRAINT ck_approval_decisions_1 CHECK (decision IN ('approved','rejected','returned'))
);
CREATE TABLE inventory.allocations (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "center_id" uuid NOT NULL,
    "request_id" uuid,
    "allocated_by" uuid NOT NULL,
    "allocation_date" date NOT NULL,
    "operation_key" uuid NOT NULL,
    "status" varchar(24) NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("operation_key"),
    UNIQUE ("id", "center_id"),
    CONSTRAINT ck_allocations_1 CHECK (status IN ('pending','posted','cancelled'))
);
CREATE TABLE inventory.allocation_lines (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "allocation_id" uuid NOT NULL,
    "center_id" uuid NOT NULL,
    "book_id" uuid NOT NULL,
    "stock_id" uuid NOT NULL,
    "quantity" integer NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("allocation_id", "book_id"),
    UNIQUE ("id", "stock_id"),
    CONSTRAINT ck_allocation_lines_1 CHECK (quantity > 0)
);
CREATE TABLE inventory.sales (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "center_id" uuid NOT NULL,
    "buyer_person_id" uuid NOT NULL,
    "seller_id" uuid NOT NULL,
    "sale_number" varchar(80) NOT NULL,
    "currency" varchar(3) NOT NULL,
    "status" varchar(24) NOT NULL,
    "operation_key" uuid NOT NULL,
    "completed_at" timestamp with time zone,
    PRIMARY KEY (id),
    UNIQUE ("center_id", "sale_number"),
    UNIQUE ("operation_key"),
    UNIQUE ("id", "center_id"),
    UNIQUE ("id", "currency"),
    CONSTRAINT ck_sales_1 CHECK (status IN ('pending','paid','cancelled','amended'))
);
CREATE TABLE inventory.sale_lines (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "sale_id" uuid NOT NULL,
    "center_id" uuid NOT NULL,
    "book_id" uuid NOT NULL,
    "stock_id" uuid NOT NULL,
    "quantity" integer NOT NULL,
    "unit_price" numeric(19,4) NOT NULL,
    "discount_amount" numeric(19,4) NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("sale_id", "book_id"),
    UNIQUE ("id", "stock_id"),
    CONSTRAINT ck_sale_lines_1 CHECK (quantity > 0),
    CONSTRAINT ck_sale_lines_2 CHECK (unit_price >= 0),
    CONSTRAINT ck_sale_lines_3 CHECK (discount_amount >= 0),
    CONSTRAINT ck_sale_lines_4 CHECK (discount_amount <= unit_price * quantity)
);
CREATE TABLE inventory.reservations (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "sale_line_id" uuid NOT NULL,
    "stock_id" uuid NOT NULL,
    "quantity" integer NOT NULL,
    "expires_at" timestamp with time zone NOT NULL,
    "status" varchar(24) NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("sale_line_id"),
    CONSTRAINT ck_reservations_1 CHECK (quantity > 0),
    CONSTRAINT ck_reservations_2 CHECK (expires_at > created_at_utc),
    CONSTRAINT ck_reservations_3 CHECK (status IN ('reserved','released','consumed','expired'))
);
CREATE TABLE finance.payment_intents (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "sale_id" uuid NOT NULL,
    "provider" varchar(80) NOT NULL,
    "method" varchar(40) NOT NULL,
    "currency" varchar(3) NOT NULL,
    "amount" numeric(19,4) NOT NULL,
    "operation_key" uuid NOT NULL,
    "status" varchar(24) NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("operation_key"),
    CONSTRAINT ck_payment_intents_1 CHECK (amount > 0),
    CONSTRAINT ck_payment_intents_2 CHECK (status IN ('pending','confirmed','failed','cancelled'))
);
CREATE TABLE finance.payment_events (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "intent_id" uuid NOT NULL,
    "provider" varchar(80) NOT NULL,
    "external_event_id" varchar(200) NOT NULL,
    "event_type" varchar(40) NOT NULL,
    "amount" numeric(19,4),
    "verified_at" timestamp with time zone,
    PRIMARY KEY (id),
    UNIQUE ("provider", "external_event_id"),
    CONSTRAINT ck_payment_events_1 CHECK (amount IS NULL OR amount >= 0)
);
CREATE TABLE finance.redemption_events (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "assignment_id" uuid NOT NULL,
    "sale_id" uuid NOT NULL,
    "amount" numeric(19,4) NOT NULL,
    "operation_key" uuid NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("operation_key"),
    UNIQUE ("assignment_id", "sale_id"),
    CONSTRAINT ck_redemption_events_1 CHECK (amount >= 0)
);
CREATE TABLE inventory.amendments (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "sale_id" uuid NOT NULL,
    "requested_by" uuid NOT NULL,
    "approved_by" uuid,
    "reason" varchar(2000) NOT NULL,
    "status" varchar(24) NOT NULL,
    "operation_key" uuid NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("operation_key")
);
CREATE TABLE inventory.stock_movements (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "stock_id" uuid NOT NULL,
    "quantity_delta" integer NOT NULL,
    "movement_type" varchar(32) NOT NULL,
    "operation_key" uuid NOT NULL,
    "actor_id" uuid NOT NULL,
    "allocation_line_id" uuid,
    "sale_line_id" uuid,
    "amendment_id" uuid,
    PRIMARY KEY (id),
    UNIQUE ("operation_key"),
    CONSTRAINT ck_stock_movements_1 CHECK (quantity_delta <> 0),
    CONSTRAINT ck_stock_movements_2 CHECK (num_nonnulls(allocation_line_id,sale_line_id,amendment_id) <= 1)
);
CREATE TABLE integration.outbox_messages (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "event_type" varchar(150) NOT NULL,
    "aggregate_id" uuid NOT NULL,
    "payload" varchar(16000) NOT NULL,
    "occurred_at" timestamp with time zone NOT NULL,
    "available_at" timestamp with time zone NOT NULL,
    "published_at" timestamp with time zone,
    "attempts" integer NOT NULL,
    "last_error_code" varchar(100),
    PRIMARY KEY (id),
    CONSTRAINT ck_outbox_messages_1 CHECK (attempts >= 0)
);
CREATE TABLE integration.inbox_messages (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "consumer" varchar(120) NOT NULL,
    "message_id" uuid NOT NULL,
    "processed_at" timestamp with time zone NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("consumer", "message_id")
);
CREATE TABLE integration.idempotency_records (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "scope" varchar(150) NOT NULL,
    "request_key" varchar(150) NOT NULL,
    "request_digest" bytea NOT NULL,
    "resource_id" uuid,
    "expires_at" timestamp with time zone NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("scope", "request_key"),
    CONSTRAINT ck_idempotency_records_1 CHECK (length(request_digest) = 32),
    CONSTRAINT ck_idempotency_records_2 CHECK (expires_at > created_at_utc)
);
CREATE TABLE integration.notification_jobs (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "recipient_person_id" uuid NOT NULL,
    "channel" varchar(30) NOT NULL,
    "template_code" varchar(100) NOT NULL,
    "status" varchar(24) NOT NULL,
    "operation_key" uuid NOT NULL,
    "available_at" timestamp with time zone NOT NULL,
    "sent_at" timestamp with time zone,
    "attempts" integer NOT NULL,
    PRIMARY KEY (id),
    UNIQUE ("operation_key"),
    CONSTRAINT ck_notification_jobs_1 CHECK (attempts >= 0)
);
CREATE TABLE integration.external_sync_jobs (
    "id" uuid NOT NULL,
    "created_at_utc" timestamp with time zone NOT NULL,
    "provider" varchar(80) NOT NULL,
    "entity_type" varchar(100) NOT NULL,
    "entity_id" uuid NOT NULL,
    "operation_key" uuid NOT NULL,
    "status" varchar(24) NOT NULL,
    "attempts" integer NOT NULL,
    "next_attempt_at" timestamp with time zone,
    "external_reference" varchar(200),
    PRIMARY KEY (id),
    UNIQUE ("operation_key"),
    CONSTRAINT ck_external_sync_jobs_1 CHECK (attempts >= 0)
);
ALTER TABLE identity.accounts ADD CONSTRAINT fk_accounts_person_id_persons FOREIGN KEY ("person_id") REFERENCES people.persons ("id") ON DELETE RESTRICT;
ALTER TABLE identity.role_permissions ADD CONSTRAINT fk_role_permissions_role_id_roles FOREIGN KEY ("role_id") REFERENCES identity.roles ("id") ON DELETE RESTRICT;
ALTER TABLE identity.role_permissions ADD CONSTRAINT fk_role_permissions_permission_id_permissions FOREIGN KEY ("permission_id") REFERENCES identity.permissions ("id") ON DELETE RESTRICT;
CREATE INDEX ix_role_permissions_permission_id ON identity.role_permissions ("permission_id");
ALTER TABLE identity.scope_grants ADD CONSTRAINT fk_scope_grants_account_id_accounts FOREIGN KEY ("account_id") REFERENCES identity.accounts ("id") ON DELETE RESTRICT;
ALTER TABLE identity.scope_grants ADD CONSTRAINT fk_scope_grants_role_id_roles FOREIGN KEY ("role_id") REFERENCES identity.roles ("id") ON DELETE RESTRICT;
ALTER TABLE identity.scope_grants ADD CONSTRAINT fk_scope_grants_unit_id_units FOREIGN KEY ("unit_id") REFERENCES organization.units ("id") ON DELETE RESTRICT;
ALTER TABLE identity.scope_grants ADD CONSTRAINT fk_scope_grants_center_id_centers FOREIGN KEY ("center_id") REFERENCES organization.centers ("id") ON DELETE RESTRICT;
ALTER TABLE identity.scope_grants ADD CONSTRAINT fk_scope_grants_granted_by_accounts FOREIGN KEY ("granted_by") REFERENCES identity.accounts ("id") ON DELETE RESTRICT;
CREATE INDEX ix_scope_grants_account_id_revoked_at ON identity.scope_grants ("account_id", "revoked_at");
CREATE INDEX ix_scope_grants_center_id ON identity.scope_grants ("center_id");
CREATE INDEX ix_scope_grants_granted_by ON identity.scope_grants ("granted_by");
CREATE INDEX ix_scope_grants_role_id ON identity.scope_grants ("role_id");
CREATE INDEX ix_scope_grants_unit_id ON identity.scope_grants ("unit_id");
ALTER TABLE identity.account_states ADD CONSTRAINT fk_account_states_account_id_accounts FOREIGN KEY ("account_id") REFERENCES identity.accounts ("id") ON DELETE RESTRICT;
ALTER TABLE identity.account_states ADD CONSTRAINT fk_account_states_actor_id_accounts FOREIGN KEY ("actor_id") REFERENCES identity.accounts ("id") ON DELETE RESTRICT;
CREATE INDEX ix_account_states_account_id_created_at_utc ON identity.account_states ("account_id", "created_at_utc");
CREATE INDEX ix_account_states_actor_id ON identity.account_states ("actor_id");
ALTER TABLE identity.activation_challenges ADD CONSTRAINT fk_activation_challenges_account_id_accounts FOREIGN KEY ("account_id") REFERENCES identity.accounts ("id") ON DELETE RESTRICT;
CREATE INDEX ix_activation_challenges_account_id ON identity.activation_challenges ("account_id");
ALTER TABLE identity.sessions ADD CONSTRAINT fk_sessions_account_id_accounts FOREIGN KEY ("account_id") REFERENCES identity.accounts ("id") ON DELETE RESTRICT;
CREATE INDEX ix_sessions_account_id_revoked_at ON identity.sessions ("account_id", "revoked_at");
ALTER TABLE identity.account_security_events ADD CONSTRAINT fk_account_security_events_account_id_accounts FOREIGN KEY ("account_id") REFERENCES identity.accounts ("id") ON DELETE RESTRICT;
CREATE INDEX ix_account_security_events_account_id_created_at_utc ON identity.account_security_events ("account_id", "created_at_utc");
ALTER TABLE finance.bank_accounts ADD CONSTRAINT fk_bank_accounts_center_id_centers FOREIGN KEY ("center_id") REFERENCES organization.centers ("id") ON DELETE RESTRICT;
ALTER TABLE finance.pos_terminals ADD CONSTRAINT fk_pos_terminals_bank_account_id_bank_accounts FOREIGN KEY ("bank_account_id") REFERENCES finance.bank_accounts ("id") ON DELETE RESTRICT;
CREATE INDEX ix_pos_terminals_bank_account_id ON finance.pos_terminals ("bank_account_id");
ALTER TABLE finance.gateway_configs ADD CONSTRAINT fk_gateway_configs_bank_account_id_bank_accounts FOREIGN KEY ("bank_account_id") REFERENCES finance.bank_accounts ("id") ON DELETE RESTRICT;
ALTER TABLE finance.gateway_configs ADD CONSTRAINT fk_gateway_configs_secret_ref_id_secret_refs FOREIGN KEY ("secret_ref_id") REFERENCES integration.secret_refs ("id") ON DELETE RESTRICT;
CREATE INDEX ix_gateway_configs_bank_account_id ON finance.gateway_configs ("bank_account_id");
CREATE INDEX ix_gateway_configs_secret_ref_id ON finance.gateway_configs ("secret_ref_id");
ALTER TABLE finance.tax_brackets ADD CONSTRAINT fk_tax_brackets_rule_id_annual_compensation_rules FOREIGN KEY ("rule_id") REFERENCES finance.annual_compensation_rules ("id") ON DELETE RESTRICT;
ALTER TABLE people.instructor_profiles ADD CONSTRAINT fk_instructor_profiles_person_id_persons FOREIGN KEY ("person_id") REFERENCES people.persons ("id") ON DELETE RESTRICT;
ALTER TABLE people.instructor_profiles ADD CONSTRAINT fk_instructor_profiles_education_id_education_defs FOREIGN KEY ("education_id") REFERENCES catalog.education_defs ("id") ON DELETE RESTRICT;
ALTER TABLE people.instructor_profiles ADD CONSTRAINT fk_instructor_profiles_job_id_job_defs FOREIGN KEY ("job_id") REFERENCES catalog.job_defs ("id") ON DELETE RESTRICT;
ALTER TABLE people.instructor_profiles ADD CONSTRAINT fk_instructor_profiles_employment_status_id_job_defs FOREIGN KEY ("employment_status_id") REFERENCES catalog.job_defs ("id") ON DELETE RESTRICT;
ALTER TABLE people.instructor_profiles ADD CONSTRAINT fk_instructor_profiles_computer_level_id_acquaintance_defs FOREIGN KEY ("computer_level_id") REFERENCES catalog.acquaintance_defs ("id") ON DELETE RESTRICT;
CREATE INDEX ix_instructor_profiles_computer_level_id ON people.instructor_profiles ("computer_level_id");
CREATE INDEX ix_instructor_profiles_education_id ON people.instructor_profiles ("education_id");
CREATE INDEX ix_instructor_profiles_employment_status_id ON people.instructor_profiles ("employment_status_id");
CREATE INDEX ix_instructor_profiles_job_id ON people.instructor_profiles ("job_id");
ALTER TABLE people.qualifications ADD CONSTRAINT fk_qualifications_instructor_id_instructor_profiles FOREIGN KEY ("instructor_id") REFERENCES people.instructor_profiles ("id") ON DELETE RESTRICT;
ALTER TABLE people.qualifications ADD CONSTRAINT fk_qualifications_education_id_education_defs FOREIGN KEY ("education_id") REFERENCES catalog.education_defs ("id") ON DELETE RESTRICT;
CREATE INDEX ix_qualifications_education_id ON people.qualifications ("education_id");
CREATE INDEX ix_qualifications_instructor_id ON people.qualifications ("instructor_id");
ALTER TABLE people.instructor_bank_refs ADD CONSTRAINT fk_instructor_bank_refs_instructor_id_instructor_profiles FOREIGN KEY ("instructor_id") REFERENCES people.instructor_profiles ("id") ON DELETE RESTRICT;
ALTER TABLE people.instructor_applications ADD CONSTRAINT fk_instructor_applications_person_id_persons FOREIGN KEY ("person_id") REFERENCES people.persons ("id") ON DELETE RESTRICT;
ALTER TABLE people.instructor_applications ADD CONSTRAINT fk_instructor_applications_center_id_centers FOREIGN KEY ("center_id") REFERENCES organization.centers ("id") ON DELETE RESTRICT;
CREATE INDEX ix_instructor_applications_center_id_status ON people.instructor_applications ("center_id", "status");
CREATE INDEX ix_instructor_applications_person_id ON people.instructor_applications ("person_id");
ALTER TABLE people.application_decisions ADD CONSTRAINT fk_application_decisions_application_id_instructo_898865b3ca FOREIGN KEY ("application_id") REFERENCES people.instructor_applications ("id") ON DELETE RESTRICT;
ALTER TABLE people.application_decisions ADD CONSTRAINT fk_application_decisions_reviewer_id_accounts FOREIGN KEY ("reviewer_id") REFERENCES identity.accounts ("id") ON DELETE RESTRICT;
CREATE INDEX ix_application_decisions_application_id ON people.application_decisions ("application_id");
CREATE INDEX ix_application_decisions_reviewer_id ON people.application_decisions ("reviewer_id");
ALTER TABLE people.conversion_events ADD CONSTRAINT fk_conversion_events_application_id_instructor_applications FOREIGN KEY ("application_id") REFERENCES people.instructor_applications ("id") ON DELETE RESTRICT;
ALTER TABLE people.conversion_events ADD CONSTRAINT fk_conversion_events_instructor_id_instructor_profiles FOREIGN KEY ("instructor_id") REFERENCES people.instructor_profiles ("id") ON DELETE RESTRICT;
ALTER TABLE people.conversion_events ADD CONSTRAINT fk_conversion_events_actor_id_accounts FOREIGN KEY ("actor_id") REFERENCES identity.accounts ("id") ON DELETE RESTRICT;
CREATE INDEX ix_conversion_events_actor_id ON people.conversion_events ("actor_id");
CREATE INDEX ix_conversion_events_instructor_id ON people.conversion_events ("instructor_id");
ALTER TABLE people.examiner_assignments ADD CONSTRAINT fk_examiner_assignments_person_id_persons FOREIGN KEY ("person_id") REFERENCES people.persons ("id") ON DELETE RESTRICT;
ALTER TABLE people.examiner_assignments ADD CONSTRAINT fk_examiner_assignments_center_id_centers FOREIGN KEY ("center_id") REFERENCES organization.centers ("id") ON DELETE RESTRICT;
CREATE INDEX ix_examiner_assignments_center_id ON people.examiner_assignments ("center_id");
ALTER TABLE people.learner_profiles ADD CONSTRAINT fk_learner_profiles_person_id_persons FOREIGN KEY ("person_id") REFERENCES people.persons ("id") ON DELETE RESTRICT;
ALTER TABLE people.learner_profiles ADD CONSTRAINT fk_learner_profiles_education_id_education_defs FOREIGN KEY ("education_id") REFERENCES catalog.education_defs ("id") ON DELETE RESTRICT;
CREATE INDEX ix_learner_profiles_education_id ON people.learner_profiles ("education_id");
ALTER TABLE people.student_profiles ADD CONSTRAINT fk_student_profiles_learner_id_learner_profiles FOREIGN KEY ("learner_id") REFERENCES people.learner_profiles ("id") ON DELETE RESTRICT;
ALTER TABLE people.learner_restrictions ADD CONSTRAINT fk_learner_restrictions_learner_id_learner_profiles FOREIGN KEY ("learner_id") REFERENCES people.learner_profiles ("id") ON DELETE RESTRICT;
ALTER TABLE people.learner_restrictions ADD CONSTRAINT fk_learner_restrictions_category_id_restriction_categories FOREIGN KEY ("category_id") REFERENCES people.restriction_categories ("id") ON DELETE RESTRICT;
ALTER TABLE people.learner_restrictions ADD CONSTRAINT fk_learner_restrictions_requested_by_accounts FOREIGN KEY ("requested_by") REFERENCES identity.accounts ("id") ON DELETE RESTRICT;
CREATE INDEX ix_learner_restrictions_category_id ON people.learner_restrictions ("category_id");
CREATE INDEX ix_learner_restrictions_learner_id_status ON people.learner_restrictions ("learner_id", "status");
CREATE INDEX ix_learner_restrictions_requested_by ON people.learner_restrictions ("requested_by");
ALTER TABLE people.restriction_decisions ADD CONSTRAINT fk_restriction_decisions_restriction_id_learner_restrictions FOREIGN KEY ("restriction_id") REFERENCES people.learner_restrictions ("id") ON DELETE RESTRICT;
ALTER TABLE people.restriction_decisions ADD CONSTRAINT fk_restriction_decisions_reviewer_id_accounts FOREIGN KEY ("reviewer_id") REFERENCES identity.accounts ("id") ON DELETE RESTRICT;
CREATE INDEX ix_restriction_decisions_restriction_id ON people.restriction_decisions ("restriction_id");
CREATE INDEX ix_restriction_decisions_reviewer_id ON people.restriction_decisions ("reviewer_id");
ALTER TABLE academic.course_definitions ADD CONSTRAINT fk_course_definitions_edu_group_id_edu_groups FOREIGN KEY ("edu_group_id") REFERENCES catalog.edu_groups ("id") ON DELETE RESTRICT;
ALTER TABLE academic.course_definitions ADD CONSTRAINT fk_course_definitions_grading_pattern_id_grading_patterns FOREIGN KEY ("grading_pattern_id") REFERENCES catalog.grading_patterns ("id") ON DELETE RESTRICT;
CREATE INDEX ix_course_definitions_edu_group_id ON academic.course_definitions ("edu_group_id");
CREATE INDEX ix_course_definitions_grading_pattern_id ON academic.course_definitions ("grading_pattern_id");
ALTER TABLE academic.courses ADD CONSTRAINT fk_courses_definition_id_course_definitions FOREIGN KEY ("definition_id") REFERENCES academic.course_definitions ("id") ON DELETE RESTRICT;
ALTER TABLE academic.courses ADD CONSTRAINT fk_courses_term_id_terms FOREIGN KEY ("term_id") REFERENCES catalog.terms ("id") ON DELETE RESTRICT;
CREATE INDEX ix_courses_definition_id ON academic.courses ("definition_id");
ALTER TABLE academic.course_instructors ADD CONSTRAINT fk_course_instructors_course_id_courses FOREIGN KEY ("course_id") REFERENCES academic.courses ("id") ON DELETE RESTRICT;
ALTER TABLE academic.course_instructors ADD CONSTRAINT fk_course_instructors_instructor_id_instructor_profiles FOREIGN KEY ("instructor_id") REFERENCES people.instructor_profiles ("id") ON DELETE RESTRICT;
CREATE INDEX ix_course_instructors_instructor_id ON academic.course_instructors ("instructor_id");
ALTER TABLE academic.enrollments ADD CONSTRAINT fk_enrollments_course_id_courses FOREIGN KEY ("course_id") REFERENCES academic.courses ("id") ON DELETE RESTRICT;
ALTER TABLE academic.enrollments ADD CONSTRAINT fk_enrollments_learner_id_learner_profiles FOREIGN KEY ("learner_id") REFERENCES people.learner_profiles ("id") ON DELETE RESTRICT;
CREATE INDEX ix_enrollments_learner_id ON academic.enrollments ("learner_id");
ALTER TABLE academic.calendar_rules ADD CONSTRAINT fk_calendar_rules_course_id_courses FOREIGN KEY ("course_id") REFERENCES academic.courses ("id") ON DELETE RESTRICT;
CREATE INDEX ix_calendar_rules_course_id ON academic.calendar_rules ("course_id");
ALTER TABLE academic.calendar_rule_days ADD CONSTRAINT fk_calendar_rule_days_rule_id_calendar_rules FOREIGN KEY ("rule_id") REFERENCES academic.calendar_rules ("id") ON DELETE RESTRICT;
ALTER TABLE academic.class_sessions ADD CONSTRAINT fk_class_sessions_course_id_courses FOREIGN KEY ("course_id") REFERENCES academic.courses ("id") ON DELETE RESTRICT;
ALTER TABLE academic.class_sessions ADD CONSTRAINT fk_class_sessions_classroom_id_classrooms FOREIGN KEY ("classroom_id") REFERENCES organization.classrooms ("id") ON DELETE RESTRICT;
ALTER TABLE academic.class_sessions ADD CONSTRAINT fk_class_sessions_instructor_id_instructor_profiles FOREIGN KEY ("instructor_id") REFERENCES people.instructor_profiles ("id") ON DELETE RESTRICT;
ALTER TABLE academic.class_sessions ADD CONSTRAINT fk_class_sessions_course_id_instructor_id_course_instructors FOREIGN KEY ("course_id", "instructor_id") REFERENCES academic.course_instructors ("course_id", "instructor_id") ON DELETE RESTRICT;
CREATE INDEX ix_class_sessions_classroom_id_starts_at ON academic.class_sessions ("classroom_id", "starts_at");
CREATE INDEX ix_class_sessions_course_id_instructor_id ON academic.class_sessions ("course_id", "instructor_id");
CREATE INDEX ix_class_sessions_instructor_id_starts_at ON academic.class_sessions ("instructor_id", "starts_at");
ALTER TABLE academic.session_conflicts ADD CONSTRAINT fk_session_conflicts_session_id_class_sessions FOREIGN KEY ("session_id") REFERENCES academic.class_sessions ("id") ON DELETE RESTRICT;
ALTER TABLE academic.session_conflicts ADD CONSTRAINT fk_session_conflicts_conflicting_session_id_class_sessions FOREIGN KEY ("conflicting_session_id") REFERENCES academic.class_sessions ("id") ON DELETE RESTRICT;
ALTER TABLE academic.session_conflicts ADD CONSTRAINT fk_session_conflicts_resolved_by_accounts FOREIGN KEY ("resolved_by") REFERENCES identity.accounts ("id") ON DELETE RESTRICT;
CREATE INDEX ix_session_conflicts_conflicting_session_id ON academic.session_conflicts ("conflicting_session_id");
CREATE INDEX ix_session_conflicts_resolved_by ON academic.session_conflicts ("resolved_by");
ALTER TABLE academic.instructor_availability_slots ADD CONSTRAINT fk_instructor_availability_slots_instructor_id_in_b1c77baa54 FOREIGN KEY ("instructor_id") REFERENCES people.instructor_profiles ("id") ON DELETE RESTRICT;
ALTER TABLE academic.instructor_availability_slots ADD CONSTRAINT fk_instructor_availability_slots_center_id_centers FOREIGN KEY ("center_id") REFERENCES organization.centers ("id") ON DELETE RESTRICT;
CREATE INDEX ix_instructor_availability_slots_center_id ON academic.instructor_availability_slots ("center_id");
CREATE INDEX ix_instructor_availability_slots_instructor_id_ends_at ON academic.instructor_availability_slots ("instructor_id", "ends_at");
ALTER TABLE academic.classroom_availability_slots ADD CONSTRAINT fk_classroom_availability_slots_classroom_id_classrooms FOREIGN KEY ("classroom_id") REFERENCES organization.classrooms ("id") ON DELETE RESTRICT;
ALTER TABLE academic.registration_links ADD CONSTRAINT fk_registration_links_course_id_courses FOREIGN KEY ("course_id") REFERENCES academic.courses ("id") ON DELETE RESTRICT;
CREATE INDEX ix_registration_links_course_id ON academic.registration_links ("course_id");
ALTER TABLE academic.term_schedule_links ADD CONSTRAINT fk_term_schedule_links_term_id_terms FOREIGN KEY ("term_id") REFERENCES catalog.terms ("id") ON DELETE RESTRICT;
CREATE INDEX ix_term_schedule_links_term_id ON academic.term_schedule_links ("term_id");
ALTER TABLE evaluation.form_versions ADD CONSTRAINT fk_form_versions_form_id_forms FOREIGN KEY ("form_id") REFERENCES evaluation.forms ("id") ON DELETE RESTRICT;
ALTER TABLE evaluation.questions ADD CONSTRAINT fk_questions_form_version_id_form_versions FOREIGN KEY ("form_version_id") REFERENCES evaluation.form_versions ("id") ON DELETE RESTRICT;
ALTER TABLE evaluation.answer_options ADD CONSTRAINT fk_answer_options_question_id_questions FOREIGN KEY ("question_id") REFERENCES evaluation.questions ("id") ON DELETE RESTRICT;
ALTER TABLE evaluation.instructor_evaluation_assignments ADD CONSTRAINT fk_instructor_evaluation_assignments_form_version_c1e5f3a510 FOREIGN KEY ("form_version_id") REFERENCES evaluation.form_versions ("id") ON DELETE RESTRICT;
ALTER TABLE evaluation.instructor_evaluation_assignments ADD CONSTRAINT fk_instructor_evaluation_assignments_course_id_courses FOREIGN KEY ("course_id") REFERENCES academic.courses ("id") ON DELETE RESTRICT;
ALTER TABLE evaluation.instructor_evaluation_assignments ADD CONSTRAINT fk_instructor_evaluation_assignments_instructor_i_56d3073e6c FOREIGN KEY ("instructor_id") REFERENCES people.instructor_profiles ("id") ON DELETE RESTRICT;
ALTER TABLE evaluation.instructor_evaluation_assignments ADD CONSTRAINT fk_instructor_evaluation_assignments_assigned_by_accounts FOREIGN KEY ("assigned_by") REFERENCES identity.accounts ("id") ON DELETE RESTRICT;
ALTER TABLE evaluation.instructor_evaluation_assignments ADD CONSTRAINT fk_instructor_evaluation_assignments_course_id_in_3f5206e0ad FOREIGN KEY ("course_id", "instructor_id") REFERENCES academic.course_instructors ("course_id", "instructor_id") ON DELETE RESTRICT;
CREATE INDEX ix_instructor_evaluation_assignments_assigned_by ON evaluation.instructor_evaluation_assignments ("assigned_by");
CREATE INDEX ix_instructor_evaluation_assignments_course_id ON evaluation.instructor_evaluation_assignments ("course_id");
CREATE INDEX ix_instructor_evaluation_assignments_course_id_instructor_id ON evaluation.instructor_evaluation_assignments ("course_id", "instructor_id");
CREATE INDEX ix_instructor_evaluation_assignments_instructor_id ON evaluation.instructor_evaluation_assignments ("instructor_id");
ALTER TABLE evaluation.course_survey_assignments ADD CONSTRAINT fk_course_survey_assignments_form_version_id_form_versions FOREIGN KEY ("form_version_id") REFERENCES evaluation.form_versions ("id") ON DELETE RESTRICT;
ALTER TABLE evaluation.course_survey_assignments ADD CONSTRAINT fk_course_survey_assignments_course_id_courses FOREIGN KEY ("course_id") REFERENCES academic.courses ("id") ON DELETE RESTRICT;
ALTER TABLE evaluation.course_survey_assignments ADD CONSTRAINT fk_course_survey_assignments_assigned_by_accounts FOREIGN KEY ("assigned_by") REFERENCES identity.accounts ("id") ON DELETE RESTRICT;
CREATE INDEX ix_course_survey_assignments_assigned_by ON evaluation.course_survey_assignments ("assigned_by");
CREATE INDEX ix_course_survey_assignments_course_id ON evaluation.course_survey_assignments ("course_id");
ALTER TABLE evaluation.survey_responses ADD CONSTRAINT fk_survey_responses_assignment_id_course_survey_assignments FOREIGN KEY ("assignment_id") REFERENCES evaluation.course_survey_assignments ("id") ON DELETE RESTRICT;
ALTER TABLE evaluation.survey_responses ADD CONSTRAINT fk_survey_responses_form_version_id_form_versions FOREIGN KEY ("form_version_id") REFERENCES evaluation.form_versions ("id") ON DELETE RESTRICT;
ALTER TABLE evaluation.survey_responses ADD CONSTRAINT fk_survey_responses_course_id_courses FOREIGN KEY ("course_id") REFERENCES academic.courses ("id") ON DELETE RESTRICT;
ALTER TABLE evaluation.survey_responses ADD CONSTRAINT fk_survey_responses_learner_id_learner_profiles FOREIGN KEY ("learner_id") REFERENCES people.learner_profiles ("id") ON DELETE RESTRICT;
ALTER TABLE evaluation.survey_responses ADD CONSTRAINT fk_survey_responses_assignment_id_form_version_id_1c24fa50bd FOREIGN KEY ("assignment_id", "form_version_id") REFERENCES evaluation.course_survey_assignments ("id", "form_version_id") ON DELETE RESTRICT;
ALTER TABLE evaluation.survey_responses ADD CONSTRAINT fk_survey_responses_assignment_id_course_id_cours_13132dedbe FOREIGN KEY ("assignment_id", "course_id") REFERENCES evaluation.course_survey_assignments ("id", "course_id") ON DELETE RESTRICT;
ALTER TABLE evaluation.survey_responses ADD CONSTRAINT fk_survey_responses_course_id_learner_id_enrollments FOREIGN KEY ("course_id", "learner_id") REFERENCES academic.enrollments ("course_id", "learner_id") ON DELETE RESTRICT;
CREATE INDEX ix_survey_responses_assignment_id_course_id ON evaluation.survey_responses ("assignment_id", "course_id");
CREATE INDEX ix_survey_responses_assignment_id_form_version_id ON evaluation.survey_responses ("assignment_id", "form_version_id");
CREATE INDEX ix_survey_responses_course_id ON evaluation.survey_responses ("course_id");
CREATE INDEX ix_survey_responses_course_id_learner_id ON evaluation.survey_responses ("course_id", "learner_id");
CREATE INDEX ix_survey_responses_form_version_id ON evaluation.survey_responses ("form_version_id");
CREATE INDEX ix_survey_responses_learner_id ON evaluation.survey_responses ("learner_id");
ALTER TABLE evaluation.survey_answers ADD CONSTRAINT fk_survey_answers_response_id_survey_responses FOREIGN KEY ("response_id") REFERENCES evaluation.survey_responses ("id") ON DELETE RESTRICT;
ALTER TABLE evaluation.survey_answers ADD CONSTRAINT fk_survey_answers_form_version_id_form_versions FOREIGN KEY ("form_version_id") REFERENCES evaluation.form_versions ("id") ON DELETE RESTRICT;
ALTER TABLE evaluation.survey_answers ADD CONSTRAINT fk_survey_answers_question_id_questions FOREIGN KEY ("question_id") REFERENCES evaluation.questions ("id") ON DELETE RESTRICT;
ALTER TABLE evaluation.survey_answers ADD CONSTRAINT fk_survey_answers_response_id_form_version_id_sur_00ba7ae196 FOREIGN KEY ("response_id", "form_version_id") REFERENCES evaluation.survey_responses ("id", "form_version_id") ON DELETE RESTRICT;
ALTER TABLE evaluation.survey_answers ADD CONSTRAINT fk_survey_answers_question_id_form_version_id_questions FOREIGN KEY ("question_id", "form_version_id") REFERENCES evaluation.questions ("id", "form_version_id") ON DELETE RESTRICT;
ALTER TABLE evaluation.survey_answers ADD CONSTRAINT fk_survey_answers_option_id_question_id_answer_options FOREIGN KEY ("option_id", "question_id") REFERENCES evaluation.answer_options ("id", "question_id") ON DELETE RESTRICT;
CREATE INDEX ix_survey_answers_form_version_id ON evaluation.survey_answers ("form_version_id");
CREATE INDEX ix_survey_answers_option_id_question_id ON evaluation.survey_answers ("option_id", "question_id");
CREATE INDEX ix_survey_answers_question_id ON evaluation.survey_answers ("question_id");
CREATE INDEX ix_survey_answers_question_id_form_version_id ON evaluation.survey_answers ("question_id", "form_version_id");
CREATE INDEX ix_survey_answers_response_id_form_version_id ON evaluation.survey_answers ("response_id", "form_version_id");
ALTER TABLE evaluation.instructor_evaluation_responses ADD CONSTRAINT fk_instructor_evaluation_responses_assignment_id__3c03d0138d FOREIGN KEY ("assignment_id") REFERENCES evaluation.instructor_evaluation_assignments ("id") ON DELETE RESTRICT;
ALTER TABLE evaluation.instructor_evaluation_responses ADD CONSTRAINT fk_instructor_evaluation_responses_form_version_i_f9362533f3 FOREIGN KEY ("form_version_id") REFERENCES evaluation.form_versions ("id") ON DELETE RESTRICT;
ALTER TABLE evaluation.instructor_evaluation_responses ADD CONSTRAINT fk_instructor_evaluation_responses_evaluator_id_accounts FOREIGN KEY ("evaluator_id") REFERENCES identity.accounts ("id") ON DELETE RESTRICT;
ALTER TABLE evaluation.instructor_evaluation_responses ADD CONSTRAINT fk_instructor_evaluation_responses_assignment_id__4f83d418aa FOREIGN KEY ("assignment_id", "form_version_id") REFERENCES evaluation.instructor_evaluation_assignments ("id", "form_version_id") ON DELETE RESTRICT;
CREATE INDEX ix_instructor_evaluation_responses_assignment_id__d5a30c5e32 ON evaluation.instructor_evaluation_responses ("assignment_id", "form_version_id");
CREATE INDEX ix_instructor_evaluation_responses_evaluator_id ON evaluation.instructor_evaluation_responses ("evaluator_id");
CREATE INDEX ix_instructor_evaluation_responses_form_version_id ON evaluation.instructor_evaluation_responses ("form_version_id");
ALTER TABLE evaluation.instructor_evaluation_answers ADD CONSTRAINT fk_instructor_evaluation_answers_response_id_inst_c631442cc7 FOREIGN KEY ("response_id") REFERENCES evaluation.instructor_evaluation_responses ("id") ON DELETE RESTRICT;
ALTER TABLE evaluation.instructor_evaluation_answers ADD CONSTRAINT fk_instructor_evaluation_answers_form_version_id__aea1d0de67 FOREIGN KEY ("form_version_id") REFERENCES evaluation.form_versions ("id") ON DELETE RESTRICT;
ALTER TABLE evaluation.instructor_evaluation_answers ADD CONSTRAINT fk_instructor_evaluation_answers_question_id_questions FOREIGN KEY ("question_id") REFERENCES evaluation.questions ("id") ON DELETE RESTRICT;
ALTER TABLE evaluation.instructor_evaluation_answers ADD CONSTRAINT fk_instructor_evaluation_answers_response_id_form_53e9f82712 FOREIGN KEY ("response_id", "form_version_id") REFERENCES evaluation.instructor_evaluation_responses ("id", "form_version_id") ON DELETE RESTRICT;
ALTER TABLE evaluation.instructor_evaluation_answers ADD CONSTRAINT fk_instructor_evaluation_answers_question_id_form_317c58ea1d FOREIGN KEY ("question_id", "form_version_id") REFERENCES evaluation.questions ("id", "form_version_id") ON DELETE RESTRICT;
ALTER TABLE evaluation.instructor_evaluation_answers ADD CONSTRAINT fk_instructor_evaluation_answers_option_id_questi_fc698b962b FOREIGN KEY ("option_id", "question_id") REFERENCES evaluation.answer_options ("id", "question_id") ON DELETE RESTRICT;
CREATE INDEX ix_instructor_evaluation_answers_form_version_id ON evaluation.instructor_evaluation_answers ("form_version_id");
CREATE INDEX ix_instructor_evaluation_answers_option_id_question_id ON evaluation.instructor_evaluation_answers ("option_id", "question_id");
CREATE INDEX ix_instructor_evaluation_answers_question_id ON evaluation.instructor_evaluation_answers ("question_id");
CREATE INDEX ix_instructor_evaluation_answers_question_id_form_version_id ON evaluation.instructor_evaluation_answers ("question_id", "form_version_id");
CREATE INDEX ix_instructor_evaluation_answers_response_id_form_version_id ON evaluation.instructor_evaluation_answers ("response_id", "form_version_id");
ALTER TABLE finance.discount_policy_versions ADD CONSTRAINT fk_discount_policy_versions_policy_id_discount_policies FOREIGN KEY ("policy_id") REFERENCES finance.discount_policies ("id") ON DELETE RESTRICT;
ALTER TABLE finance.discount_limits ADD CONSTRAINT fk_discount_limits_version_id_discount_policy_versions FOREIGN KEY ("version_id") REFERENCES finance.discount_policy_versions ("id") ON DELETE RESTRICT;
ALTER TABLE finance.discount_import_batches ADD CONSTRAINT fk_discount_import_batches_version_id_discount_po_11a00e13da FOREIGN KEY ("version_id") REFERENCES finance.discount_policy_versions ("id") ON DELETE RESTRICT;
ALTER TABLE finance.discount_import_batches ADD CONSTRAINT fk_discount_import_batches_requested_by_accounts FOREIGN KEY ("requested_by") REFERENCES identity.accounts ("id") ON DELETE RESTRICT;
CREATE INDEX ix_discount_import_batches_requested_by ON finance.discount_import_batches ("requested_by");
ALTER TABLE finance.discount_assignments ADD CONSTRAINT fk_discount_assignments_version_id_discount_policy_versions FOREIGN KEY ("version_id") REFERENCES finance.discount_policy_versions ("id") ON DELETE RESTRICT;
ALTER TABLE finance.discount_assignments ADD CONSTRAINT fk_discount_assignments_learner_id_learner_profiles FOREIGN KEY ("learner_id") REFERENCES people.learner_profiles ("id") ON DELETE RESTRICT;
ALTER TABLE finance.discount_assignments ADD CONSTRAINT fk_discount_assignments_import_batch_id_discount__addb37cd6a FOREIGN KEY ("import_batch_id") REFERENCES finance.discount_import_batches ("id") ON DELETE RESTRICT;
ALTER TABLE finance.discount_assignments ADD CONSTRAINT fk_discount_assignments_assigned_by_accounts FOREIGN KEY ("assigned_by") REFERENCES identity.accounts ("id") ON DELETE RESTRICT;
ALTER TABLE finance.discount_assignments ADD CONSTRAINT fk_discount_assignments_import_batch_id_version_i_e8a5b56400 FOREIGN KEY ("import_batch_id", "version_id") REFERENCES finance.discount_import_batches ("id", "version_id") ON DELETE RESTRICT;
CREATE INDEX ix_discount_assignments_assigned_by ON finance.discount_assignments ("assigned_by");
CREATE INDEX ix_discount_assignments_import_batch_id ON finance.discount_assignments ("import_batch_id");
CREATE INDEX ix_discount_assignments_import_batch_id_version_id ON finance.discount_assignments ("import_batch_id", "version_id");
CREATE INDEX ix_discount_assignments_learner_id ON finance.discount_assignments ("learner_id");
ALTER TABLE planning.center_targets ADD CONSTRAINT fk_center_targets_center_id_centers FOREIGN KEY ("center_id") REFERENCES organization.centers ("id") ON DELETE RESTRICT;
ALTER TABLE planning.target_breakdowns ADD CONSTRAINT fk_target_breakdowns_target_id_center_targets FOREIGN KEY ("target_id") REFERENCES planning.center_targets ("id") ON DELETE RESTRICT;
ALTER TABLE inventory.center_stock ADD CONSTRAINT fk_center_stock_center_id_centers FOREIGN KEY ("center_id") REFERENCES organization.centers ("id") ON DELETE RESTRICT;
ALTER TABLE inventory.center_stock ADD CONSTRAINT fk_center_stock_book_id_books_list FOREIGN KEY ("book_id") REFERENCES catalog.books_list ("id") ON DELETE RESTRICT;
CREATE INDEX ix_center_stock_book_id ON inventory.center_stock ("book_id");
ALTER TABLE inventory.book_requests ADD CONSTRAINT fk_book_requests_center_id_centers FOREIGN KEY ("center_id") REFERENCES organization.centers ("id") ON DELETE RESTRICT;
ALTER TABLE inventory.book_requests ADD CONSTRAINT fk_book_requests_requested_by_accounts FOREIGN KEY ("requested_by") REFERENCES identity.accounts ("id") ON DELETE RESTRICT;
CREATE INDEX ix_book_requests_center_id_status ON inventory.book_requests ("center_id", "status");
CREATE INDEX ix_book_requests_requested_by ON inventory.book_requests ("requested_by");
ALTER TABLE inventory.request_lines ADD CONSTRAINT fk_request_lines_request_id_book_requests FOREIGN KEY ("request_id") REFERENCES inventory.book_requests ("id") ON DELETE RESTRICT;
ALTER TABLE inventory.request_lines ADD CONSTRAINT fk_request_lines_book_id_books_list FOREIGN KEY ("book_id") REFERENCES catalog.books_list ("id") ON DELETE RESTRICT;
CREATE INDEX ix_request_lines_book_id ON inventory.request_lines ("book_id");
ALTER TABLE inventory.approval_decisions ADD CONSTRAINT fk_approval_decisions_request_id_book_requests FOREIGN KEY ("request_id") REFERENCES inventory.book_requests ("id") ON DELETE RESTRICT;
ALTER TABLE inventory.approval_decisions ADD CONSTRAINT fk_approval_decisions_reviewer_id_accounts FOREIGN KEY ("reviewer_id") REFERENCES identity.accounts ("id") ON DELETE RESTRICT;
CREATE INDEX ix_approval_decisions_request_id ON inventory.approval_decisions ("request_id");
CREATE INDEX ix_approval_decisions_reviewer_id ON inventory.approval_decisions ("reviewer_id");
ALTER TABLE inventory.allocations ADD CONSTRAINT fk_allocations_center_id_centers FOREIGN KEY ("center_id") REFERENCES organization.centers ("id") ON DELETE RESTRICT;
ALTER TABLE inventory.allocations ADD CONSTRAINT fk_allocations_request_id_book_requests FOREIGN KEY ("request_id") REFERENCES inventory.book_requests ("id") ON DELETE RESTRICT;
ALTER TABLE inventory.allocations ADD CONSTRAINT fk_allocations_allocated_by_accounts FOREIGN KEY ("allocated_by") REFERENCES identity.accounts ("id") ON DELETE RESTRICT;
ALTER TABLE inventory.allocations ADD CONSTRAINT fk_allocations_request_id_center_id_book_requests FOREIGN KEY ("request_id", "center_id") REFERENCES inventory.book_requests ("id", "center_id") ON DELETE RESTRICT;
CREATE INDEX ix_allocations_allocated_by ON inventory.allocations ("allocated_by");
CREATE INDEX ix_allocations_center_id ON inventory.allocations ("center_id");
CREATE INDEX ix_allocations_request_id ON inventory.allocations ("request_id");
CREATE INDEX ix_allocations_request_id_center_id ON inventory.allocations ("request_id", "center_id");
ALTER TABLE inventory.allocation_lines ADD CONSTRAINT fk_allocation_lines_allocation_id_allocations FOREIGN KEY ("allocation_id") REFERENCES inventory.allocations ("id") ON DELETE RESTRICT;
ALTER TABLE inventory.allocation_lines ADD CONSTRAINT fk_allocation_lines_center_id_centers FOREIGN KEY ("center_id") REFERENCES organization.centers ("id") ON DELETE RESTRICT;
ALTER TABLE inventory.allocation_lines ADD CONSTRAINT fk_allocation_lines_book_id_books_list FOREIGN KEY ("book_id") REFERENCES catalog.books_list ("id") ON DELETE RESTRICT;
ALTER TABLE inventory.allocation_lines ADD CONSTRAINT fk_allocation_lines_allocation_id_center_id_allocations FOREIGN KEY ("allocation_id", "center_id") REFERENCES inventory.allocations ("id", "center_id") ON DELETE RESTRICT;
ALTER TABLE inventory.allocation_lines ADD CONSTRAINT fk_allocation_lines_stock_id_center_id_book_id_center_stock FOREIGN KEY ("stock_id", "center_id", "book_id") REFERENCES inventory.center_stock ("id", "center_id", "book_id") ON DELETE RESTRICT;
CREATE INDEX ix_allocation_lines_allocation_id_center_id ON inventory.allocation_lines ("allocation_id", "center_id");
CREATE INDEX ix_allocation_lines_book_id ON inventory.allocation_lines ("book_id");
CREATE INDEX ix_allocation_lines_center_id ON inventory.allocation_lines ("center_id");
CREATE INDEX ix_allocation_lines_stock_id_center_id_book_id ON inventory.allocation_lines ("stock_id", "center_id", "book_id");
ALTER TABLE inventory.sales ADD CONSTRAINT fk_sales_center_id_centers FOREIGN KEY ("center_id") REFERENCES organization.centers ("id") ON DELETE RESTRICT;
ALTER TABLE inventory.sales ADD CONSTRAINT fk_sales_buyer_person_id_persons FOREIGN KEY ("buyer_person_id") REFERENCES people.persons ("id") ON DELETE RESTRICT;
ALTER TABLE inventory.sales ADD CONSTRAINT fk_sales_seller_id_accounts FOREIGN KEY ("seller_id") REFERENCES identity.accounts ("id") ON DELETE RESTRICT;
CREATE INDEX ix_sales_buyer_person_id ON inventory.sales ("buyer_person_id");
CREATE INDEX ix_sales_center_id_created_at_utc ON inventory.sales ("center_id", "created_at_utc");
CREATE INDEX ix_sales_seller_id ON inventory.sales ("seller_id");
ALTER TABLE inventory.sale_lines ADD CONSTRAINT fk_sale_lines_sale_id_sales FOREIGN KEY ("sale_id") REFERENCES inventory.sales ("id") ON DELETE RESTRICT;
ALTER TABLE inventory.sale_lines ADD CONSTRAINT fk_sale_lines_center_id_centers FOREIGN KEY ("center_id") REFERENCES organization.centers ("id") ON DELETE RESTRICT;
ALTER TABLE inventory.sale_lines ADD CONSTRAINT fk_sale_lines_book_id_books_list FOREIGN KEY ("book_id") REFERENCES catalog.books_list ("id") ON DELETE RESTRICT;
ALTER TABLE inventory.sale_lines ADD CONSTRAINT fk_sale_lines_sale_id_center_id_sales FOREIGN KEY ("sale_id", "center_id") REFERENCES inventory.sales ("id", "center_id") ON DELETE RESTRICT;
ALTER TABLE inventory.sale_lines ADD CONSTRAINT fk_sale_lines_stock_id_center_id_book_id_center_stock FOREIGN KEY ("stock_id", "center_id", "book_id") REFERENCES inventory.center_stock ("id", "center_id", "book_id") ON DELETE RESTRICT;
CREATE INDEX ix_sale_lines_book_id ON inventory.sale_lines ("book_id");
CREATE INDEX ix_sale_lines_center_id ON inventory.sale_lines ("center_id");
CREATE INDEX ix_sale_lines_sale_id_center_id ON inventory.sale_lines ("sale_id", "center_id");
CREATE INDEX ix_sale_lines_stock_id_center_id_book_id ON inventory.sale_lines ("stock_id", "center_id", "book_id");
ALTER TABLE inventory.reservations ADD CONSTRAINT fk_reservations_sale_line_id_sale_lines FOREIGN KEY ("sale_line_id") REFERENCES inventory.sale_lines ("id") ON DELETE RESTRICT;
ALTER TABLE inventory.reservations ADD CONSTRAINT fk_reservations_sale_line_id_stock_id_sale_lines FOREIGN KEY ("sale_line_id", "stock_id") REFERENCES inventory.sale_lines ("id", "stock_id") ON DELETE RESTRICT;
CREATE INDEX ix_reservations_sale_line_id_stock_id ON inventory.reservations ("sale_line_id", "stock_id");
CREATE INDEX ix_reservations_stock_id_status ON inventory.reservations ("stock_id", "status");
ALTER TABLE finance.payment_intents ADD CONSTRAINT fk_payment_intents_sale_id_sales FOREIGN KEY ("sale_id") REFERENCES inventory.sales ("id") ON DELETE RESTRICT;
ALTER TABLE finance.payment_intents ADD CONSTRAINT fk_payment_intents_sale_id_currency_sales FOREIGN KEY ("sale_id", "currency") REFERENCES inventory.sales ("id", "currency") ON DELETE RESTRICT;
CREATE INDEX ix_payment_intents_sale_id ON finance.payment_intents ("sale_id");
CREATE INDEX ix_payment_intents_sale_id_currency ON finance.payment_intents ("sale_id", "currency");
ALTER TABLE finance.payment_events ADD CONSTRAINT fk_payment_events_intent_id_payment_intents FOREIGN KEY ("intent_id") REFERENCES finance.payment_intents ("id") ON DELETE RESTRICT;
CREATE INDEX ix_payment_events_intent_id ON finance.payment_events ("intent_id");
ALTER TABLE finance.redemption_events ADD CONSTRAINT fk_redemption_events_assignment_id_discount_assignments FOREIGN KEY ("assignment_id") REFERENCES finance.discount_assignments ("id") ON DELETE RESTRICT;
ALTER TABLE finance.redemption_events ADD CONSTRAINT fk_redemption_events_sale_id_sales FOREIGN KEY ("sale_id") REFERENCES inventory.sales ("id") ON DELETE RESTRICT;
CREATE INDEX ix_redemption_events_sale_id ON finance.redemption_events ("sale_id");
ALTER TABLE inventory.amendments ADD CONSTRAINT fk_amendments_sale_id_sales FOREIGN KEY ("sale_id") REFERENCES inventory.sales ("id") ON DELETE RESTRICT;
ALTER TABLE inventory.amendments ADD CONSTRAINT fk_amendments_requested_by_accounts FOREIGN KEY ("requested_by") REFERENCES identity.accounts ("id") ON DELETE RESTRICT;
ALTER TABLE inventory.amendments ADD CONSTRAINT fk_amendments_approved_by_accounts FOREIGN KEY ("approved_by") REFERENCES identity.accounts ("id") ON DELETE RESTRICT;
CREATE INDEX ix_amendments_approved_by ON inventory.amendments ("approved_by");
CREATE INDEX ix_amendments_requested_by ON inventory.amendments ("requested_by");
CREATE INDEX ix_amendments_sale_id ON inventory.amendments ("sale_id");
ALTER TABLE inventory.stock_movements ADD CONSTRAINT fk_stock_movements_stock_id_center_stock FOREIGN KEY ("stock_id") REFERENCES inventory.center_stock ("id") ON DELETE RESTRICT;
ALTER TABLE inventory.stock_movements ADD CONSTRAINT fk_stock_movements_actor_id_accounts FOREIGN KEY ("actor_id") REFERENCES identity.accounts ("id") ON DELETE RESTRICT;
ALTER TABLE inventory.stock_movements ADD CONSTRAINT fk_stock_movements_allocation_line_id_allocation_lines FOREIGN KEY ("allocation_line_id") REFERENCES inventory.allocation_lines ("id") ON DELETE RESTRICT;
ALTER TABLE inventory.stock_movements ADD CONSTRAINT fk_stock_movements_sale_line_id_sale_lines FOREIGN KEY ("sale_line_id") REFERENCES inventory.sale_lines ("id") ON DELETE RESTRICT;
ALTER TABLE inventory.stock_movements ADD CONSTRAINT fk_stock_movements_amendment_id_amendments FOREIGN KEY ("amendment_id") REFERENCES inventory.amendments ("id") ON DELETE RESTRICT;
ALTER TABLE inventory.stock_movements ADD CONSTRAINT fk_stock_movements_allocation_line_id_stock_id_al_c3c19ee821 FOREIGN KEY ("allocation_line_id", "stock_id") REFERENCES inventory.allocation_lines ("id", "stock_id") ON DELETE RESTRICT;
ALTER TABLE inventory.stock_movements ADD CONSTRAINT fk_stock_movements_sale_line_id_stock_id_sale_lines FOREIGN KEY ("sale_line_id", "stock_id") REFERENCES inventory.sale_lines ("id", "stock_id") ON DELETE RESTRICT;
CREATE INDEX ix_stock_movements_actor_id ON inventory.stock_movements ("actor_id");
CREATE INDEX ix_stock_movements_allocation_line_id ON inventory.stock_movements ("allocation_line_id");
CREATE INDEX ix_stock_movements_allocation_line_id_stock_id ON inventory.stock_movements ("allocation_line_id", "stock_id");
CREATE INDEX ix_stock_movements_amendment_id ON inventory.stock_movements ("amendment_id");
CREATE INDEX ix_stock_movements_sale_line_id ON inventory.stock_movements ("sale_line_id");
CREATE INDEX ix_stock_movements_sale_line_id_stock_id ON inventory.stock_movements ("sale_line_id", "stock_id");
CREATE INDEX ix_stock_movements_stock_id_created_at_utc ON inventory.stock_movements ("stock_id", "created_at_utc");
CREATE INDEX ix_outbox_messages_published_at_available_at ON integration.outbox_messages ("published_at", "available_at");
ALTER TABLE integration.notification_jobs ADD CONSTRAINT fk_notification_jobs_recipient_person_id_persons FOREIGN KEY ("recipient_person_id") REFERENCES people.persons ("id") ON DELETE RESTRICT;
CREATE INDEX ix_notification_jobs_recipient_person_id ON integration.notification_jobs ("recipient_person_id");
CREATE INDEX ix_notification_jobs_status_available_at ON integration.notification_jobs ("status", "available_at");
CREATE INDEX ix_external_sync_jobs_status_next_attempt_at ON integration.external_sync_jobs ("status", "next_attempt_at");
COMMIT;
