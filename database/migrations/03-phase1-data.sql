DO $EFHistory$
BEGIN
    IF pg_catalog.to_regclass('phase1_data.__ef_migrations_history') IS NULL THEN
        BEGIN
            DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'phase1_data') THEN
        CREATE SCHEMA phase1_data;
    END IF;
END $EF$;
        EXCEPTION WHEN duplicate_schema OR duplicate_table OR duplicate_object OR unique_violation THEN
            NULL;
        END;
        PERFORM 1 FROM pg_catalog.pg_class LIMIT 1;
        BEGIN
            CREATE TABLE IF NOT EXISTS phase1_data.__ef_migrations_history (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL,
    CONSTRAINT "PK___ef_migrations_history" PRIMARY KEY ("MigrationId")
);
        EXCEPTION WHEN duplicate_schema OR duplicate_table OR duplicate_object OR unique_violation THEN
            NULL;
        END;
        PERFORM 1 FROM pg_catalog.pg_class LIMIT 1;
    END IF;
END $EFHistory$;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
        IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'identity') THEN
            CREATE SCHEMA identity;
        END IF;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
        IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'inventory') THEN
            CREATE SCHEMA inventory;
        END IF;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
        IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'finance') THEN
            CREATE SCHEMA finance;
        END IF;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
        IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'evaluation') THEN
            CREATE SCHEMA evaluation;
        END IF;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
        IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'people') THEN
            CREATE SCHEMA people;
        END IF;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
        IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'academic') THEN
            CREATE SCHEMA academic;
        END IF;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
        IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'planning') THEN
            CREATE SCHEMA planning;
        END IF;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
        IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'integration') THEN
            CREATE SCHEMA integration;
        END IF;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE finance.annual_compensation_rules (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        year integer NOT NULL,
        monthly_salary numeric(19,4) NOT NULL,
        tax_exemption numeric(19,4) NOT NULL,
        currency character varying(3) NOT NULL,
        status character varying(20) NOT NULL,
        CONSTRAINT "PK_annual_compensation_rules" PRIMARY KEY (id),
        CONSTRAINT ck_annual_compensation_rules_1 CHECK (year > 0),
        CONSTRAINT ck_annual_compensation_rules_2 CHECK (monthly_salary >= 0),
        CONSTRAINT ck_annual_compensation_rules_3 CHECK (tax_exemption >= 0)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE finance.bank_accounts (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        center_id uuid NOT NULL,
        account_type character varying(50) NOT NULL,
        usage character varying(80) NOT NULL,
        iban_ciphertext bytea NOT NULL,
        iban_digest bytea NOT NULL,
        account_number_ciphertext bytea,
        card_number_ciphertext bytea,
        bank_name character varying(150),
        branch character varying(150),
        is_active boolean NOT NULL,
        CONSTRAINT "PK_bank_accounts" PRIMARY KEY (id),
        CONSTRAINT ck_bank_accounts_1 CHECK (length(iban_digest) = 32),
        CONSTRAINT "FK_bank_accounts_centers_center_id" FOREIGN KEY (center_id) REFERENCES organization.centers (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE inventory.center_stock (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        center_id uuid NOT NULL,
        book_id uuid NOT NULL,
        on_hand integer NOT NULL,
        reserved integer NOT NULL,
        reorder_level integer NOT NULL,
        version uuid NOT NULL,
        CONSTRAINT "PK_center_stock" PRIMARY KEY (id),
        CONSTRAINT "AK_center_stock_id_center_id_book_id" UNIQUE (id, center_id, book_id),
        CONSTRAINT ck_center_stock_1 CHECK (on_hand >= 0),
        CONSTRAINT ck_center_stock_2 CHECK (reserved >= 0),
        CONSTRAINT ck_center_stock_3 CHECK (reserved <= on_hand),
        CONSTRAINT ck_center_stock_4 CHECK (reorder_level >= 0),
        CONSTRAINT "FK_center_stock_books_list_book_id" FOREIGN KEY (book_id) REFERENCES catalog.books_list (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_center_stock_centers_center_id" FOREIGN KEY (center_id) REFERENCES organization.centers (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE planning.center_targets (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        center_id uuid NOT NULL,
        year integer NOT NULL,
        name character varying(200) NOT NULL,
        target_total integer NOT NULL,
        student_growth_pct numeric(19,4) NOT NULL,
        income_growth_pct numeric(19,4) NOT NULL,
        status character varying(24) NOT NULL,
        CONSTRAINT "PK_center_targets" PRIMARY KEY (id),
        CONSTRAINT ck_center_targets_1 CHECK (year > 0),
        CONSTRAINT ck_center_targets_2 CHECK (target_total >= 0),
        CONSTRAINT "FK_center_targets_centers_center_id" FOREIGN KEY (center_id) REFERENCES organization.centers (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE academic.classroom_availability_slots (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        classroom_id uuid NOT NULL,
        starts_at timestamp with time zone NOT NULL,
        ends_at timestamp with time zone NOT NULL,
        available boolean NOT NULL,
        CONSTRAINT "PK_classroom_availability_slots" PRIMARY KEY (id),
        CONSTRAINT ck_classroom_availability_slots_1 CHECK (ends_at > starts_at),
        CONSTRAINT "FK_classroom_availability_slots_classrooms_classroom_id" FOREIGN KEY (classroom_id) REFERENCES organization.classrooms (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE academic.course_definitions (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        edu_group_id uuid NOT NULL,
        code character varying(80) NOT NULL,
        title character varying(200) NOT NULL,
        grading_pattern_id uuid,
        is_active boolean NOT NULL,
        CONSTRAINT "PK_course_definitions" PRIMARY KEY (id),
        CONSTRAINT "FK_course_definitions_edu_groups_edu_group_id" FOREIGN KEY (edu_group_id) REFERENCES catalog.edu_groups (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_course_definitions_grading_patterns_grading_pattern_id" FOREIGN KEY (grading_pattern_id) REFERENCES catalog.grading_patterns (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE finance.discount_policies (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        code character varying(80) NOT NULL,
        name character varying(200) NOT NULL,
        is_active boolean NOT NULL,
        CONSTRAINT "PK_discount_policies" PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE integration.external_sync_jobs (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        provider character varying(80) NOT NULL,
        entity_type character varying(100) NOT NULL,
        entity_id uuid NOT NULL,
        operation_key uuid NOT NULL,
        status character varying(24) NOT NULL,
        attempts integer NOT NULL,
        next_attempt_at timestamp with time zone,
        external_reference character varying(200),
        CONSTRAINT "PK_external_sync_jobs" PRIMARY KEY (id),
        CONSTRAINT ck_external_sync_jobs_1 CHECK (attempts >= 0)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE evaluation.forms (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        code character varying(80) NOT NULL,
        name character varying(200) NOT NULL,
        form_type character varying(40) NOT NULL,
        is_active boolean NOT NULL,
        CONSTRAINT "PK_forms" PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE integration.idempotency_records (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        scope character varying(150) NOT NULL,
        request_key character varying(150) NOT NULL,
        request_digest bytea NOT NULL,
        resource_id uuid,
        expires_at timestamp with time zone NOT NULL,
        CONSTRAINT "PK_idempotency_records" PRIMARY KEY (id),
        CONSTRAINT ck_idempotency_records_1 CHECK (length(request_digest) = 32),
        CONSTRAINT ck_idempotency_records_2 CHECK (expires_at > created_at_utc)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE integration.inbox_messages (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        consumer character varying(120) NOT NULL,
        message_id uuid NOT NULL,
        processed_at timestamp with time zone NOT NULL,
        CONSTRAINT "PK_inbox_messages" PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE integration.outbox_messages (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        event_type character varying(150) NOT NULL,
        aggregate_id uuid NOT NULL,
        payload character varying(16000) NOT NULL,
        occurred_at timestamp with time zone NOT NULL,
        available_at timestamp with time zone NOT NULL,
        published_at timestamp with time zone,
        attempts integer NOT NULL,
        last_error_code character varying(100),
        CONSTRAINT "PK_outbox_messages" PRIMARY KEY (id),
        CONSTRAINT ck_outbox_messages_1 CHECK (attempts >= 0)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE identity.permissions (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        code character varying(150) NOT NULL,
        description character varying(1000),
        CONSTRAINT "PK_permissions" PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE people.persons (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        national_id_digest bytea,
        national_id_ciphertext bytea,
        full_name character varying(200) NOT NULL,
        father_name character varying(150),
        mobile_ciphertext bytea,
        email_ciphertext bytea,
        birth_date_ciphertext bytea,
        gender character varying(32),
        marital_status character varying(32),
        is_active boolean NOT NULL,
        CONSTRAINT "PK_persons" PRIMARY KEY (id),
        CONSTRAINT ck_persons_1 CHECK (length(national_id_digest) = 32)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE people.restriction_categories (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        code character varying(80) NOT NULL,
        name character varying(200) NOT NULL,
        description character varying(1000),
        is_active boolean NOT NULL,
        CONSTRAINT "PK_restriction_categories" PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE identity.roles (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        code character varying(80) NOT NULL,
        name character varying(150) NOT NULL,
        description character varying(1000),
        is_active boolean NOT NULL,
        CONSTRAINT "PK_roles" PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE integration.secret_refs (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        provider character varying(80) NOT NULL,
        secret_locator character varying(400) NOT NULL,
        version character varying(80),
        revoked_at timestamp with time zone,
        CONSTRAINT "PK_secret_refs" PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE academic.term_schedule_links (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        term_id uuid NOT NULL,
        slug character varying(120) NOT NULL,
        published_at timestamp with time zone,
        revoked_at timestamp with time zone,
        CONSTRAINT "PK_term_schedule_links" PRIMARY KEY (id),
        CONSTRAINT "FK_term_schedule_links_terms_term_id" FOREIGN KEY (term_id) REFERENCES catalog.terms (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE finance.tax_brackets (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        rule_id uuid NOT NULL,
        lower_bound numeric(19,4) NOT NULL,
        upper_bound numeric(19,4),
        rate numeric(19,4) NOT NULL,
        CONSTRAINT "PK_tax_brackets" PRIMARY KEY (id),
        CONSTRAINT ck_tax_brackets_1 CHECK (lower_bound >= 0),
        CONSTRAINT ck_tax_brackets_2 CHECK (upper_bound IS NULL OR upper_bound > lower_bound),
        CONSTRAINT ck_tax_brackets_3 CHECK (rate BETWEEN 0 AND 100),
        CONSTRAINT "FK_tax_brackets_annual_compensation_rules_rule_id" FOREIGN KEY (rule_id) REFERENCES finance.annual_compensation_rules (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE finance.pos_terminals (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        bank_account_id uuid NOT NULL,
        provider character varying(80) NOT NULL,
        terminal_code character varying(100) NOT NULL,
        serial_number character varying(100),
        connection_type character varying(40),
        is_active boolean NOT NULL,
        CONSTRAINT "PK_pos_terminals" PRIMARY KEY (id),
        CONSTRAINT "FK_pos_terminals_bank_accounts_bank_account_id" FOREIGN KEY (bank_account_id) REFERENCES finance.bank_accounts (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE planning.target_breakdowns (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        target_id uuid NOT NULL,
        education_type character varying(40) NOT NULL,
        contract_type character varying(40) NOT NULL,
        delivery_type character varying(40) NOT NULL,
        target_count integer NOT NULL,
        CONSTRAINT "PK_target_breakdowns" PRIMARY KEY (id),
        CONSTRAINT ck_target_breakdowns_1 CHECK (target_count >= 0),
        CONSTRAINT "FK_target_breakdowns_center_targets_target_id" FOREIGN KEY (target_id) REFERENCES planning.center_targets (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE academic.courses (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        definition_id uuid NOT NULL,
        term_id uuid NOT NULL,
        code character varying(80) NOT NULL,
        capacity integer NOT NULL,
        status character varying(24) NOT NULL,
        CONSTRAINT "PK_courses" PRIMARY KEY (id),
        CONSTRAINT ck_courses_1 CHECK (capacity > 0),
        CONSTRAINT ck_courses_2 CHECK (status IN ('draft','published','confirmed','closed','cancelled')),
        CONSTRAINT "FK_courses_course_definitions_definition_id" FOREIGN KEY (definition_id) REFERENCES academic.course_definitions (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_courses_terms_term_id" FOREIGN KEY (term_id) REFERENCES catalog.terms (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE finance.discount_policy_versions (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        policy_id uuid NOT NULL,
        version_number integer NOT NULL,
        discount_type character varying(24) NOT NULL,
        general_value numeric(19,4) NOT NULL,
        special_value numeric(19,4),
        currency character varying(3),
        stackable boolean NOT NULL,
        starts_at timestamp with time zone,
        ends_at timestamp with time zone,
        CONSTRAINT "PK_discount_policy_versions" PRIMARY KEY (id),
        CONSTRAINT ck_discount_policy_versions_1 CHECK (version_number > 0),
        CONSTRAINT ck_discount_policy_versions_2 CHECK (general_value >= 0),
        CONSTRAINT ck_discount_policy_versions_3 CHECK (special_value IS NULL OR special_value >= 0),
        CONSTRAINT ck_discount_policy_versions_4 CHECK (discount_type IN ('fixed','percent')),
        CONSTRAINT ck_discount_policy_versions_5 CHECK (discount_type <> 'percent' OR (general_value <= 100 AND (special_value IS NULL OR special_value <= 100))),
        CONSTRAINT ck_discount_policy_versions_6 CHECK (discount_type <> 'fixed' OR currency IS NOT NULL),
        CONSTRAINT ck_discount_policy_versions_7 CHECK (ends_at IS NULL OR starts_at IS NULL OR ends_at > starts_at),
        CONSTRAINT "FK_discount_policy_versions_discount_policies_policy_id" FOREIGN KEY (policy_id) REFERENCES finance.discount_policies (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE evaluation.form_versions (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        form_id uuid NOT NULL,
        version_number integer NOT NULL,
        max_score numeric(19,4) NOT NULL,
        min_pass numeric(19,4) NOT NULL,
        status character varying(24) NOT NULL,
        published_at timestamp with time zone,
        CONSTRAINT "PK_form_versions" PRIMARY KEY (id),
        CONSTRAINT ck_form_versions_1 CHECK (version_number > 0),
        CONSTRAINT ck_form_versions_2 CHECK (max_score > 0),
        CONSTRAINT ck_form_versions_3 CHECK (min_pass BETWEEN 0 AND max_score),
        CONSTRAINT ck_form_versions_4 CHECK (status IN ('draft','published','retired')),
        CONSTRAINT "FK_form_versions_forms_form_id" FOREIGN KEY (form_id) REFERENCES evaluation.forms (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE identity.accounts (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        person_id uuid NOT NULL,
        issuer character varying(300) NOT NULL,
        subject character varying(300) NOT NULL,
        status character varying(24) NOT NULL,
        last_login_at timestamp with time zone,
        revoked_at timestamp with time zone,
        CONSTRAINT "PK_accounts" PRIMARY KEY (id),
        CONSTRAINT ck_accounts_1 CHECK (status IN ('pending','active','suspended','revoked')),
        CONSTRAINT "FK_accounts_persons_person_id" FOREIGN KEY (person_id) REFERENCES people.persons (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE people.examiner_assignments (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        person_id uuid NOT NULL,
        center_id uuid NOT NULL,
        specialty character varying(200) NOT NULL,
        valid_from date NOT NULL,
        valid_until date,
        CONSTRAINT "PK_examiner_assignments" PRIMARY KEY (id),
        CONSTRAINT ck_examiner_assignments_1 CHECK (valid_until IS NULL OR valid_until >= valid_from),
        CONSTRAINT "FK_examiner_assignments_centers_center_id" FOREIGN KEY (center_id) REFERENCES organization.centers (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_examiner_assignments_persons_person_id" FOREIGN KEY (person_id) REFERENCES people.persons (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE people.instructor_applications (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        person_id uuid NOT NULL,
        center_id uuid NOT NULL,
        submitted_at timestamp with time zone NOT NULL,
        status character varying(24) NOT NULL,
        note character varying(2000),
        CONSTRAINT "PK_instructor_applications" PRIMARY KEY (id),
        CONSTRAINT ck_instructor_applications_1 CHECK (status IN ('pending','approved','rejected','withdrawn')),
        CONSTRAINT "FK_instructor_applications_centers_center_id" FOREIGN KEY (center_id) REFERENCES organization.centers (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_instructor_applications_persons_person_id" FOREIGN KEY (person_id) REFERENCES people.persons (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE people.instructor_profiles (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        person_id uuid NOT NULL,
        education_id uuid,
        major character varying(200),
        university character varying(200),
        english_level character varying(80),
        job_id uuid,
        employment_status_id uuid,
        computer_level_id uuid,
        financial_file_status character varying(40),
        start_date date,
        website character varying(500),
        skills character varying(2000),
        status character varying(24) NOT NULL,
        CONSTRAINT "PK_instructor_profiles" PRIMARY KEY (id),
        CONSTRAINT ck_instructor_profiles_1 CHECK (status IN ('pending','active','inactive')),
        CONSTRAINT "FK_instructor_profiles_acquaintance_defs_computer_level_id" FOREIGN KEY (computer_level_id) REFERENCES catalog.acquaintance_defs (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_instructor_profiles_education_defs_education_id" FOREIGN KEY (education_id) REFERENCES catalog.education_defs (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_instructor_profiles_job_defs_employment_status_id" FOREIGN KEY (employment_status_id) REFERENCES catalog.job_defs (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_instructor_profiles_job_defs_job_id" FOREIGN KEY (job_id) REFERENCES catalog.job_defs (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_instructor_profiles_persons_person_id" FOREIGN KEY (person_id) REFERENCES people.persons (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE people.learner_profiles (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        person_id uuid NOT NULL,
        education_id uuid,
        status character varying(24) NOT NULL,
        CONSTRAINT "PK_learner_profiles" PRIMARY KEY (id),
        CONSTRAINT ck_learner_profiles_1 CHECK (status IN ('pending','active','inactive')),
        CONSTRAINT "FK_learner_profiles_education_defs_education_id" FOREIGN KEY (education_id) REFERENCES catalog.education_defs (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_learner_profiles_persons_person_id" FOREIGN KEY (person_id) REFERENCES people.persons (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE integration.notification_jobs (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        recipient_person_id uuid NOT NULL,
        channel character varying(30) NOT NULL,
        template_code character varying(100) NOT NULL,
        status character varying(24) NOT NULL,
        operation_key uuid NOT NULL,
        available_at timestamp with time zone NOT NULL,
        sent_at timestamp with time zone,
        attempts integer NOT NULL,
        CONSTRAINT "PK_notification_jobs" PRIMARY KEY (id),
        CONSTRAINT ck_notification_jobs_1 CHECK (attempts >= 0),
        CONSTRAINT "FK_notification_jobs_persons_recipient_person_id" FOREIGN KEY (recipient_person_id) REFERENCES people.persons (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE identity.role_permissions (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        role_id uuid NOT NULL,
        permission_id uuid NOT NULL,
        CONSTRAINT "PK_role_permissions" PRIMARY KEY (id),
        CONSTRAINT "FK_role_permissions_permissions_permission_id" FOREIGN KEY (permission_id) REFERENCES identity.permissions (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_role_permissions_roles_role_id" FOREIGN KEY (role_id) REFERENCES identity.roles (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE finance.gateway_configs (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        bank_account_id uuid NOT NULL,
        provider character varying(80) NOT NULL,
        merchant_code character varying(150) NOT NULL,
        secret_ref_id uuid NOT NULL,
        is_active boolean NOT NULL,
        CONSTRAINT "PK_gateway_configs" PRIMARY KEY (id),
        CONSTRAINT "FK_gateway_configs_bank_accounts_bank_account_id" FOREIGN KEY (bank_account_id) REFERENCES finance.bank_accounts (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_gateway_configs_secret_refs_secret_ref_id" FOREIGN KEY (secret_ref_id) REFERENCES integration.secret_refs (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE academic.calendar_rules (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        course_id uuid NOT NULL,
        start_date date NOT NULL,
        session_count integer NOT NULL,
        include_fridays boolean NOT NULL,
        timezone character varying(80) NOT NULL,
        CONSTRAINT "PK_calendar_rules" PRIMARY KEY (id),
        CONSTRAINT ck_calendar_rules_1 CHECK (session_count > 0),
        CONSTRAINT "FK_calendar_rules_courses_course_id" FOREIGN KEY (course_id) REFERENCES academic.courses (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE academic.registration_links (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        course_id uuid NOT NULL,
        slug character varying(120) NOT NULL,
        expires_at timestamp with time zone,
        revoked_at timestamp with time zone,
        published_at timestamp with time zone,
        CONSTRAINT "PK_registration_links" PRIMARY KEY (id),
        CONSTRAINT "FK_registration_links_courses_course_id" FOREIGN KEY (course_id) REFERENCES academic.courses (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE finance.discount_limits (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        version_id uuid NOT NULL,
        total_uses integer,
        per_person_uses integer,
        CONSTRAINT "PK_discount_limits" PRIMARY KEY (id),
        CONSTRAINT ck_discount_limits_1 CHECK (total_uses IS NULL OR total_uses > 0),
        CONSTRAINT ck_discount_limits_2 CHECK (per_person_uses IS NULL OR per_person_uses > 0),
        CONSTRAINT "FK_discount_limits_discount_policy_versions_version_id" FOREIGN KEY (version_id) REFERENCES finance.discount_policy_versions (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE evaluation.questions (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        form_version_id uuid NOT NULL,
        position integer NOT NULL,
        prompt character varying(2000) NOT NULL,
        question_type character varying(40) NOT NULL,
        weight numeric(19,4) NOT NULL,
        required boolean NOT NULL,
        CONSTRAINT "PK_questions" PRIMARY KEY (id),
        CONSTRAINT "AK_questions_id_form_version_id" UNIQUE (id, form_version_id),
        CONSTRAINT ck_questions_1 CHECK (position > 0),
        CONSTRAINT ck_questions_2 CHECK (weight >= 0),
        CONSTRAINT "FK_questions_form_versions_form_version_id" FOREIGN KEY (form_version_id) REFERENCES evaluation.form_versions (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE identity.account_security_events (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        account_id uuid,
        event_type character varying(80) NOT NULL,
        correlation_id character varying(100) NOT NULL,
        outcome character varying(30) NOT NULL,
        CONSTRAINT "PK_account_security_events" PRIMARY KEY (id),
        CONSTRAINT "FK_account_security_events_accounts_account_id" FOREIGN KEY (account_id) REFERENCES identity.accounts (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE identity.account_states (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        account_id uuid NOT NULL,
        actor_id uuid NOT NULL,
        previous_status character varying(24) NOT NULL,
        new_status character varying(24) NOT NULL,
        reason character varying(1000) NOT NULL,
        CONSTRAINT "PK_account_states" PRIMARY KEY (id),
        CONSTRAINT ck_account_states_1 CHECK (new_status IN ('pending','active','suspended','revoked')),
        CONSTRAINT "FK_account_states_accounts_account_id" FOREIGN KEY (account_id) REFERENCES identity.accounts (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_account_states_accounts_actor_id" FOREIGN KEY (actor_id) REFERENCES identity.accounts (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE identity.activation_challenges (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        account_id uuid NOT NULL,
        purpose character varying(40) NOT NULL,
        token_digest bytea NOT NULL,
        expires_at timestamp with time zone NOT NULL,
        consumed_at timestamp with time zone,
        attempt_count integer NOT NULL,
        CONSTRAINT "PK_activation_challenges" PRIMARY KEY (id),
        CONSTRAINT ck_activation_challenges_1 CHECK (length(token_digest) = 32),
        CONSTRAINT ck_activation_challenges_2 CHECK (expires_at > created_at_utc),
        CONSTRAINT ck_activation_challenges_3 CHECK (attempt_count >= 0),
        CONSTRAINT "FK_activation_challenges_accounts_account_id" FOREIGN KEY (account_id) REFERENCES identity.accounts (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE inventory.book_requests (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        center_id uuid NOT NULL,
        requested_by uuid NOT NULL,
        note character varying(2000),
        status character varying(24) NOT NULL,
        CONSTRAINT "PK_book_requests" PRIMARY KEY (id),
        CONSTRAINT "AK_book_requests_id_center_id" UNIQUE (id, center_id),
        CONSTRAINT ck_book_requests_1 CHECK (status IN ('draft','submitted','approved','rejected','fulfilled','cancelled')),
        CONSTRAINT "FK_book_requests_accounts_requested_by" FOREIGN KEY (requested_by) REFERENCES identity.accounts (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_book_requests_centers_center_id" FOREIGN KEY (center_id) REFERENCES organization.centers (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE evaluation.course_survey_assignments (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        form_version_id uuid NOT NULL,
        course_id uuid NOT NULL,
        assigned_by uuid NOT NULL,
        opens_at timestamp with time zone NOT NULL,
        closes_at timestamp with time zone NOT NULL,
        CONSTRAINT "PK_course_survey_assignments" PRIMARY KEY (id),
        CONSTRAINT "AK_course_survey_assignments_id_course_id" UNIQUE (id, course_id),
        CONSTRAINT "AK_course_survey_assignments_id_form_version_id" UNIQUE (id, form_version_id),
        CONSTRAINT ck_course_survey_assignments_1 CHECK (closes_at > opens_at),
        CONSTRAINT "FK_course_survey_assignments_accounts_assigned_by" FOREIGN KEY (assigned_by) REFERENCES identity.accounts (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_course_survey_assignments_courses_course_id" FOREIGN KEY (course_id) REFERENCES academic.courses (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_course_survey_assignments_form_versions_form_version_id" FOREIGN KEY (form_version_id) REFERENCES evaluation.form_versions (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE finance.discount_import_batches (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        version_id uuid NOT NULL,
        requested_by uuid NOT NULL,
        source_digest bytea NOT NULL,
        status character varying(24) NOT NULL,
        CONSTRAINT "PK_discount_import_batches" PRIMARY KEY (id),
        CONSTRAINT "AK_discount_import_batches_id_version_id" UNIQUE (id, version_id),
        CONSTRAINT ck_discount_import_batches_1 CHECK (length(source_digest) = 32),
        CONSTRAINT "FK_discount_import_batches_accounts_requested_by" FOREIGN KEY (requested_by) REFERENCES identity.accounts (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_discount_import_batches_discount_policy_versions_version_id" FOREIGN KEY (version_id) REFERENCES finance.discount_policy_versions (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE inventory.sales (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        center_id uuid NOT NULL,
        buyer_person_id uuid NOT NULL,
        seller_id uuid NOT NULL,
        sale_number character varying(80) NOT NULL,
        currency character varying(3) NOT NULL,
        status character varying(24) NOT NULL,
        operation_key uuid NOT NULL,
        completed_at timestamp with time zone,
        CONSTRAINT "PK_sales" PRIMARY KEY (id),
        CONSTRAINT "AK_sales_id_center_id" UNIQUE (id, center_id),
        CONSTRAINT "AK_sales_id_currency" UNIQUE (id, currency),
        CONSTRAINT ck_sales_1 CHECK (status IN ('pending','paid','cancelled','amended')),
        CONSTRAINT "FK_sales_accounts_seller_id" FOREIGN KEY (seller_id) REFERENCES identity.accounts (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_sales_centers_center_id" FOREIGN KEY (center_id) REFERENCES organization.centers (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_sales_persons_buyer_person_id" FOREIGN KEY (buyer_person_id) REFERENCES people.persons (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE identity.scope_grants (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        account_id uuid NOT NULL,
        role_id uuid NOT NULL,
        unit_id uuid,
        center_id uuid,
        granted_by uuid NOT NULL,
        valid_from timestamp with time zone NOT NULL,
        valid_until timestamp with time zone,
        revoked_at timestamp with time zone,
        CONSTRAINT "PK_scope_grants" PRIMARY KEY (id),
        CONSTRAINT ck_scope_grants_1 CHECK (NOT (unit_id IS NOT NULL AND center_id IS NOT NULL)),
        CONSTRAINT ck_scope_grants_2 CHECK (valid_until IS NULL OR valid_until > valid_from),
        CONSTRAINT "FK_scope_grants_accounts_account_id" FOREIGN KEY (account_id) REFERENCES identity.accounts (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_scope_grants_accounts_granted_by" FOREIGN KEY (granted_by) REFERENCES identity.accounts (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_scope_grants_centers_center_id" FOREIGN KEY (center_id) REFERENCES organization.centers (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_scope_grants_roles_role_id" FOREIGN KEY (role_id) REFERENCES identity.roles (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_scope_grants_units_unit_id" FOREIGN KEY (unit_id) REFERENCES organization.units (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE identity.sessions (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        account_id uuid NOT NULL,
        session_digest bytea NOT NULL,
        expires_at timestamp with time zone NOT NULL,
        revoked_at timestamp with time zone,
        CONSTRAINT "PK_sessions" PRIMARY KEY (id),
        CONSTRAINT ck_sessions_1 CHECK (length(session_digest) = 32),
        CONSTRAINT ck_sessions_2 CHECK (expires_at > created_at_utc),
        CONSTRAINT "FK_sessions_accounts_account_id" FOREIGN KEY (account_id) REFERENCES identity.accounts (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE people.application_decisions (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        application_id uuid NOT NULL,
        reviewer_id uuid NOT NULL,
        decision character varying(24) NOT NULL,
        note character varying(2000),
        CONSTRAINT "PK_application_decisions" PRIMARY KEY (id),
        CONSTRAINT ck_application_decisions_1 CHECK (decision IN ('approved','rejected','returned')),
        CONSTRAINT "FK_application_decisions_accounts_reviewer_id" FOREIGN KEY (reviewer_id) REFERENCES identity.accounts (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_application_decisions_instructor_applications_application_id" FOREIGN KEY (application_id) REFERENCES people.instructor_applications (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE people.conversion_events (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        application_id uuid NOT NULL,
        instructor_id uuid NOT NULL,
        actor_id uuid NOT NULL,
        CONSTRAINT "PK_conversion_events" PRIMARY KEY (id),
        CONSTRAINT "FK_conversion_events_accounts_actor_id" FOREIGN KEY (actor_id) REFERENCES identity.accounts (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_conversion_events_instructor_applications_application_id" FOREIGN KEY (application_id) REFERENCES people.instructor_applications (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_conversion_events_instructor_profiles_instructor_id" FOREIGN KEY (instructor_id) REFERENCES people.instructor_profiles (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE academic.course_instructors (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        course_id uuid NOT NULL,
        instructor_id uuid NOT NULL,
        role character varying(40) NOT NULL,
        CONSTRAINT "PK_course_instructors" PRIMARY KEY (id),
        CONSTRAINT "AK_course_instructors_course_id_instructor_id" UNIQUE (course_id, instructor_id),
        CONSTRAINT "FK_course_instructors_courses_course_id" FOREIGN KEY (course_id) REFERENCES academic.courses (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_course_instructors_instructor_profiles_instructor_id" FOREIGN KEY (instructor_id) REFERENCES people.instructor_profiles (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE academic.instructor_availability_slots (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        instructor_id uuid NOT NULL,
        center_id uuid NOT NULL,
        starts_at timestamp with time zone NOT NULL,
        ends_at timestamp with time zone NOT NULL,
        status character varying(24) NOT NULL,
        CONSTRAINT "PK_instructor_availability_slots" PRIMARY KEY (id),
        CONSTRAINT ck_instructor_availability_slots_1 CHECK (ends_at > starts_at),
        CONSTRAINT "FK_instructor_availability_slots_centers_center_id" FOREIGN KEY (center_id) REFERENCES organization.centers (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_instructor_availability_slots_instructor_profiles_instructo~" FOREIGN KEY (instructor_id) REFERENCES people.instructor_profiles (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE people.instructor_bank_refs (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        instructor_id uuid NOT NULL,
        iban_ciphertext bytea NOT NULL,
        iban_digest bytea NOT NULL,
        card_ciphertext bytea,
        bank_name character varying(150),
        is_active boolean NOT NULL,
        CONSTRAINT "PK_instructor_bank_refs" PRIMARY KEY (id),
        CONSTRAINT ck_instructor_bank_refs_1 CHECK (length(iban_digest) = 32),
        CONSTRAINT "FK_instructor_bank_refs_instructor_profiles_instructor_id" FOREIGN KEY (instructor_id) REFERENCES people.instructor_profiles (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE people.qualifications (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        instructor_id uuid NOT NULL,
        education_id uuid,
        title character varying(200) NOT NULL,
        issuer character varying(200),
        issued_on date,
        evidence_ref character varying(400),
        CONSTRAINT "PK_qualifications" PRIMARY KEY (id),
        CONSTRAINT "FK_qualifications_education_defs_education_id" FOREIGN KEY (education_id) REFERENCES catalog.education_defs (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_qualifications_instructor_profiles_instructor_id" FOREIGN KEY (instructor_id) REFERENCES people.instructor_profiles (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE academic.enrollments (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        course_id uuid NOT NULL,
        learner_id uuid NOT NULL,
        status character varying(24) NOT NULL,
        CONSTRAINT "PK_enrollments" PRIMARY KEY (id),
        CONSTRAINT "AK_enrollments_course_id_learner_id" UNIQUE (course_id, learner_id),
        CONSTRAINT ck_enrollments_1 CHECK (status IN ('pending','registered','withdrawn','completed')),
        CONSTRAINT "FK_enrollments_courses_course_id" FOREIGN KEY (course_id) REFERENCES academic.courses (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_enrollments_learner_profiles_learner_id" FOREIGN KEY (learner_id) REFERENCES people.learner_profiles (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE people.learner_restrictions (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        learner_id uuid NOT NULL,
        category_id uuid NOT NULL,
        requested_by uuid NOT NULL,
        reason character varying(2000) NOT NULL,
        status character varying(24) NOT NULL,
        valid_from timestamp with time zone NOT NULL,
        valid_until timestamp with time zone,
        CONSTRAINT "PK_learner_restrictions" PRIMARY KEY (id),
        CONSTRAINT ck_learner_restrictions_1 CHECK (status IN ('pending','active','rejected','revoked')),
        CONSTRAINT ck_learner_restrictions_2 CHECK (valid_until IS NULL OR valid_until > valid_from),
        CONSTRAINT "FK_learner_restrictions_accounts_requested_by" FOREIGN KEY (requested_by) REFERENCES identity.accounts (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_learner_restrictions_learner_profiles_learner_id" FOREIGN KEY (learner_id) REFERENCES people.learner_profiles (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_learner_restrictions_restriction_categories_category_id" FOREIGN KEY (category_id) REFERENCES people.restriction_categories (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE people.student_profiles (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        learner_id uuid NOT NULL,
        student_code_ciphertext bytea,
        university character varying(200) NOT NULL,
        major character varying(200),
        CONSTRAINT "PK_student_profiles" PRIMARY KEY (id),
        CONSTRAINT "FK_student_profiles_learner_profiles_learner_id" FOREIGN KEY (learner_id) REFERENCES people.learner_profiles (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE academic.calendar_rule_days (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        rule_id uuid NOT NULL,
        day_of_week integer NOT NULL,
        start_minute integer NOT NULL,
        duration_minutes integer NOT NULL,
        CONSTRAINT "PK_calendar_rule_days" PRIMARY KEY (id),
        CONSTRAINT ck_calendar_rule_days_1 CHECK (day_of_week BETWEEN 0 AND 6),
        CONSTRAINT ck_calendar_rule_days_2 CHECK (start_minute BETWEEN 0 AND 1439),
        CONSTRAINT ck_calendar_rule_days_3 CHECK (duration_minutes > 0),
        CONSTRAINT ck_calendar_rule_days_4 CHECK (start_minute + duration_minutes <= 1440),
        CONSTRAINT "FK_calendar_rule_days_calendar_rules_rule_id" FOREIGN KEY (rule_id) REFERENCES academic.calendar_rules (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE evaluation.answer_options (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        question_id uuid NOT NULL,
        position integer NOT NULL,
        label character varying(1000) NOT NULL,
        score numeric(19,4) NOT NULL,
        CONSTRAINT "PK_answer_options" PRIMARY KEY (id),
        CONSTRAINT "AK_answer_options_id_question_id" UNIQUE (id, question_id),
        CONSTRAINT ck_answer_options_1 CHECK (position > 0),
        CONSTRAINT ck_answer_options_2 CHECK (score >= 0),
        CONSTRAINT "FK_answer_options_questions_question_id" FOREIGN KEY (question_id) REFERENCES evaluation.questions (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE inventory.allocations (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        center_id uuid NOT NULL,
        request_id uuid,
        allocated_by uuid NOT NULL,
        allocation_date date NOT NULL,
        operation_key uuid NOT NULL,
        status character varying(24) NOT NULL,
        CONSTRAINT "PK_allocations" PRIMARY KEY (id),
        CONSTRAINT "AK_allocations_id_center_id" UNIQUE (id, center_id),
        CONSTRAINT ck_allocations_1 CHECK (status IN ('pending','posted','cancelled')),
        CONSTRAINT "FK_allocations_accounts_allocated_by" FOREIGN KEY (allocated_by) REFERENCES identity.accounts (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_allocations_book_requests_request_id" FOREIGN KEY (request_id) REFERENCES inventory.book_requests (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_allocations_book_requests_request_id_center_id" FOREIGN KEY (request_id, center_id) REFERENCES inventory.book_requests (id, center_id) ON DELETE RESTRICT,
        CONSTRAINT "FK_allocations_centers_center_id" FOREIGN KEY (center_id) REFERENCES organization.centers (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE inventory.approval_decisions (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        request_id uuid NOT NULL,
        reviewer_id uuid NOT NULL,
        decision character varying(24) NOT NULL,
        reason character varying(1000),
        CONSTRAINT "PK_approval_decisions" PRIMARY KEY (id),
        CONSTRAINT ck_approval_decisions_1 CHECK (decision IN ('approved','rejected','returned')),
        CONSTRAINT "FK_approval_decisions_accounts_reviewer_id" FOREIGN KEY (reviewer_id) REFERENCES identity.accounts (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_approval_decisions_book_requests_request_id" FOREIGN KEY (request_id) REFERENCES inventory.book_requests (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE inventory.request_lines (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        request_id uuid NOT NULL,
        book_id uuid NOT NULL,
        quantity integer NOT NULL,
        CONSTRAINT "PK_request_lines" PRIMARY KEY (id),
        CONSTRAINT ck_request_lines_1 CHECK (quantity > 0),
        CONSTRAINT "FK_request_lines_book_requests_request_id" FOREIGN KEY (request_id) REFERENCES inventory.book_requests (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_request_lines_books_list_book_id" FOREIGN KEY (book_id) REFERENCES catalog.books_list (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE finance.discount_assignments (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        version_id uuid NOT NULL,
        learner_id uuid NOT NULL,
        import_batch_id uuid,
        assigned_by uuid NOT NULL,
        revoked_at timestamp with time zone,
        CONSTRAINT "PK_discount_assignments" PRIMARY KEY (id),
        CONSTRAINT "FK_discount_assignments_accounts_assigned_by" FOREIGN KEY (assigned_by) REFERENCES identity.accounts (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_discount_assignments_discount_import_batches_import_batch_id" FOREIGN KEY (import_batch_id) REFERENCES finance.discount_import_batches (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_discount_assignments_discount_import_batches_import_batch_i~" FOREIGN KEY (import_batch_id, version_id) REFERENCES finance.discount_import_batches (id, version_id) ON DELETE RESTRICT,
        CONSTRAINT "FK_discount_assignments_discount_policy_versions_version_id" FOREIGN KEY (version_id) REFERENCES finance.discount_policy_versions (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_discount_assignments_learner_profiles_learner_id" FOREIGN KEY (learner_id) REFERENCES people.learner_profiles (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE inventory.amendments (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        sale_id uuid NOT NULL,
        requested_by uuid NOT NULL,
        approved_by uuid,
        reason character varying(2000) NOT NULL,
        status character varying(24) NOT NULL,
        operation_key uuid NOT NULL,
        CONSTRAINT "PK_amendments" PRIMARY KEY (id),
        CONSTRAINT "FK_amendments_accounts_approved_by" FOREIGN KEY (approved_by) REFERENCES identity.accounts (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_amendments_accounts_requested_by" FOREIGN KEY (requested_by) REFERENCES identity.accounts (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_amendments_sales_sale_id" FOREIGN KEY (sale_id) REFERENCES inventory.sales (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE finance.payment_intents (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        sale_id uuid NOT NULL,
        provider character varying(80) NOT NULL,
        method character varying(40) NOT NULL,
        currency character varying(3) NOT NULL,
        amount numeric(19,4) NOT NULL,
        operation_key uuid NOT NULL,
        status character varying(24) NOT NULL,
        CONSTRAINT "PK_payment_intents" PRIMARY KEY (id),
        CONSTRAINT ck_payment_intents_1 CHECK (amount > 0),
        CONSTRAINT ck_payment_intents_2 CHECK (status IN ('pending','confirmed','failed','cancelled')),
        CONSTRAINT "FK_payment_intents_sales_sale_id" FOREIGN KEY (sale_id) REFERENCES inventory.sales (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_payment_intents_sales_sale_id_currency" FOREIGN KEY (sale_id, currency) REFERENCES inventory.sales (id, currency) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE inventory.sale_lines (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        sale_id uuid NOT NULL,
        center_id uuid NOT NULL,
        book_id uuid NOT NULL,
        stock_id uuid NOT NULL,
        quantity integer NOT NULL,
        unit_price numeric(19,4) NOT NULL,
        discount_amount numeric(19,4) NOT NULL,
        CONSTRAINT "PK_sale_lines" PRIMARY KEY (id),
        CONSTRAINT "AK_sale_lines_id_stock_id" UNIQUE (id, stock_id),
        CONSTRAINT ck_sale_lines_1 CHECK (quantity > 0),
        CONSTRAINT ck_sale_lines_2 CHECK (unit_price >= 0),
        CONSTRAINT ck_sale_lines_3 CHECK (discount_amount >= 0),
        CONSTRAINT ck_sale_lines_4 CHECK (discount_amount <= unit_price * quantity),
        CONSTRAINT "FK_sale_lines_books_list_book_id" FOREIGN KEY (book_id) REFERENCES catalog.books_list (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_sale_lines_center_stock_stock_id_center_id_book_id" FOREIGN KEY (stock_id, center_id, book_id) REFERENCES inventory.center_stock (id, center_id, book_id) ON DELETE RESTRICT,
        CONSTRAINT "FK_sale_lines_centers_center_id" FOREIGN KEY (center_id) REFERENCES organization.centers (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_sale_lines_sales_sale_id" FOREIGN KEY (sale_id) REFERENCES inventory.sales (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_sale_lines_sales_sale_id_center_id" FOREIGN KEY (sale_id, center_id) REFERENCES inventory.sales (id, center_id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE academic.class_sessions (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        course_id uuid NOT NULL,
        classroom_id uuid,
        instructor_id uuid NOT NULL,
        starts_at timestamp with time zone NOT NULL,
        ends_at timestamp with time zone NOT NULL,
        status character varying(24) NOT NULL,
        CONSTRAINT "PK_class_sessions" PRIMARY KEY (id),
        CONSTRAINT ck_class_sessions_1 CHECK (ends_at > starts_at),
        CONSTRAINT ck_class_sessions_2 CHECK (status IN ('scheduled','held','cancelled')),
        CONSTRAINT "FK_class_sessions_classrooms_classroom_id" FOREIGN KEY (classroom_id) REFERENCES organization.classrooms (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_class_sessions_course_instructors_course_id_instructor_id" FOREIGN KEY (course_id, instructor_id) REFERENCES academic.course_instructors (course_id, instructor_id) ON DELETE RESTRICT,
        CONSTRAINT "FK_class_sessions_courses_course_id" FOREIGN KEY (course_id) REFERENCES academic.courses (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_class_sessions_instructor_profiles_instructor_id" FOREIGN KEY (instructor_id) REFERENCES people.instructor_profiles (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE evaluation.instructor_evaluation_assignments (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        form_version_id uuid NOT NULL,
        course_id uuid NOT NULL,
        instructor_id uuid NOT NULL,
        assigned_by uuid NOT NULL,
        opens_at timestamp with time zone NOT NULL,
        closes_at timestamp with time zone NOT NULL,
        CONSTRAINT "PK_instructor_evaluation_assignments" PRIMARY KEY (id),
        CONSTRAINT "AK_instructor_evaluation_assignments_id_form_version_id" UNIQUE (id, form_version_id),
        CONSTRAINT ck_instructor_evaluation_assignments_1 CHECK (closes_at > opens_at),
        CONSTRAINT "FK_instructor_evaluation_assignments_accounts_assigned_by" FOREIGN KEY (assigned_by) REFERENCES identity.accounts (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_instructor_evaluation_assignments_course_instructors_course~" FOREIGN KEY (course_id, instructor_id) REFERENCES academic.course_instructors (course_id, instructor_id) ON DELETE RESTRICT,
        CONSTRAINT "FK_instructor_evaluation_assignments_courses_course_id" FOREIGN KEY (course_id) REFERENCES academic.courses (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_instructor_evaluation_assignments_form_versions_form_versio~" FOREIGN KEY (form_version_id) REFERENCES evaluation.form_versions (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_instructor_evaluation_assignments_instructor_profiles_instr~" FOREIGN KEY (instructor_id) REFERENCES people.instructor_profiles (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE evaluation.survey_responses (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        assignment_id uuid NOT NULL,
        form_version_id uuid NOT NULL,
        course_id uuid NOT NULL,
        learner_id uuid NOT NULL,
        submitted_at timestamp with time zone,
        CONSTRAINT "PK_survey_responses" PRIMARY KEY (id),
        CONSTRAINT "AK_survey_responses_id_form_version_id" UNIQUE (id, form_version_id),
        CONSTRAINT "FK_survey_responses_course_survey_assignments_assignment_id" FOREIGN KEY (assignment_id) REFERENCES evaluation.course_survey_assignments (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_survey_responses_course_survey_assignments_assignment_id_co~" FOREIGN KEY (assignment_id, course_id) REFERENCES evaluation.course_survey_assignments (id, course_id) ON DELETE RESTRICT,
        CONSTRAINT "FK_survey_responses_course_survey_assignments_assignment_id_fo~" FOREIGN KEY (assignment_id, form_version_id) REFERENCES evaluation.course_survey_assignments (id, form_version_id) ON DELETE RESTRICT,
        CONSTRAINT "FK_survey_responses_courses_course_id" FOREIGN KEY (course_id) REFERENCES academic.courses (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_survey_responses_enrollments_course_id_learner_id" FOREIGN KEY (course_id, learner_id) REFERENCES academic.enrollments (course_id, learner_id) ON DELETE RESTRICT,
        CONSTRAINT "FK_survey_responses_form_versions_form_version_id" FOREIGN KEY (form_version_id) REFERENCES evaluation.form_versions (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_survey_responses_learner_profiles_learner_id" FOREIGN KEY (learner_id) REFERENCES people.learner_profiles (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE people.restriction_decisions (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        restriction_id uuid NOT NULL,
        reviewer_id uuid NOT NULL,
        decision character varying(24) NOT NULL,
        reason character varying(2000),
        CONSTRAINT "PK_restriction_decisions" PRIMARY KEY (id),
        CONSTRAINT ck_restriction_decisions_1 CHECK (decision IN ('approved','rejected','revoked')),
        CONSTRAINT "FK_restriction_decisions_accounts_reviewer_id" FOREIGN KEY (reviewer_id) REFERENCES identity.accounts (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_restriction_decisions_learner_restrictions_restriction_id" FOREIGN KEY (restriction_id) REFERENCES people.learner_restrictions (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE inventory.allocation_lines (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        allocation_id uuid NOT NULL,
        center_id uuid NOT NULL,
        book_id uuid NOT NULL,
        stock_id uuid NOT NULL,
        quantity integer NOT NULL,
        CONSTRAINT "PK_allocation_lines" PRIMARY KEY (id),
        CONSTRAINT "AK_allocation_lines_id_stock_id" UNIQUE (id, stock_id),
        CONSTRAINT ck_allocation_lines_1 CHECK (quantity > 0),
        CONSTRAINT "FK_allocation_lines_allocations_allocation_id" FOREIGN KEY (allocation_id) REFERENCES inventory.allocations (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_allocation_lines_allocations_allocation_id_center_id" FOREIGN KEY (allocation_id, center_id) REFERENCES inventory.allocations (id, center_id) ON DELETE RESTRICT,
        CONSTRAINT "FK_allocation_lines_books_list_book_id" FOREIGN KEY (book_id) REFERENCES catalog.books_list (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_allocation_lines_center_stock_stock_id_center_id_book_id" FOREIGN KEY (stock_id, center_id, book_id) REFERENCES inventory.center_stock (id, center_id, book_id) ON DELETE RESTRICT,
        CONSTRAINT "FK_allocation_lines_centers_center_id" FOREIGN KEY (center_id) REFERENCES organization.centers (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE finance.redemption_events (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        assignment_id uuid NOT NULL,
        sale_id uuid NOT NULL,
        amount numeric(19,4) NOT NULL,
        operation_key uuid NOT NULL,
        CONSTRAINT "PK_redemption_events" PRIMARY KEY (id),
        CONSTRAINT ck_redemption_events_1 CHECK (amount >= 0),
        CONSTRAINT "FK_redemption_events_discount_assignments_assignment_id" FOREIGN KEY (assignment_id) REFERENCES finance.discount_assignments (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_redemption_events_sales_sale_id" FOREIGN KEY (sale_id) REFERENCES inventory.sales (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE finance.payment_events (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        intent_id uuid NOT NULL,
        provider character varying(80) NOT NULL,
        external_event_id character varying(200) NOT NULL,
        event_type character varying(40) NOT NULL,
        amount numeric(19,4),
        verified_at timestamp with time zone,
        CONSTRAINT "PK_payment_events" PRIMARY KEY (id),
        CONSTRAINT ck_payment_events_1 CHECK (amount IS NULL OR amount >= 0),
        CONSTRAINT "FK_payment_events_payment_intents_intent_id" FOREIGN KEY (intent_id) REFERENCES finance.payment_intents (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE inventory.reservations (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        sale_line_id uuid NOT NULL,
        stock_id uuid NOT NULL,
        quantity integer NOT NULL,
        expires_at timestamp with time zone NOT NULL,
        status character varying(24) NOT NULL,
        CONSTRAINT "PK_reservations" PRIMARY KEY (id),
        CONSTRAINT ck_reservations_1 CHECK (quantity > 0),
        CONSTRAINT ck_reservations_2 CHECK (expires_at > created_at_utc),
        CONSTRAINT ck_reservations_3 CHECK (status IN ('reserved','released','consumed','expired')),
        CONSTRAINT "FK_reservations_sale_lines_sale_line_id" FOREIGN KEY (sale_line_id) REFERENCES inventory.sale_lines (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_reservations_sale_lines_sale_line_id_stock_id" FOREIGN KEY (sale_line_id, stock_id) REFERENCES inventory.sale_lines (id, stock_id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE academic.session_conflicts (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        session_id uuid NOT NULL,
        conflicting_session_id uuid NOT NULL,
        conflict_type character varying(40) NOT NULL,
        status character varying(24) NOT NULL,
        resolved_by uuid,
        reason character varying(1000),
        CONSTRAINT "PK_session_conflicts" PRIMARY KEY (id),
        CONSTRAINT ck_session_conflicts_1 CHECK (session_id <> conflicting_session_id),
        CONSTRAINT "FK_session_conflicts_accounts_resolved_by" FOREIGN KEY (resolved_by) REFERENCES identity.accounts (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_session_conflicts_class_sessions_conflicting_session_id" FOREIGN KEY (conflicting_session_id) REFERENCES academic.class_sessions (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_session_conflicts_class_sessions_session_id" FOREIGN KEY (session_id) REFERENCES academic.class_sessions (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE evaluation.instructor_evaluation_responses (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        assignment_id uuid NOT NULL,
        form_version_id uuid NOT NULL,
        evaluator_id uuid NOT NULL,
        submitted_at timestamp with time zone,
        total_score numeric(19,4),
        CONSTRAINT "PK_instructor_evaluation_responses" PRIMARY KEY (id),
        CONSTRAINT "AK_instructor_evaluation_responses_id_form_version_id" UNIQUE (id, form_version_id),
        CONSTRAINT ck_instructor_evaluation_responses_1 CHECK (total_score IS NULL OR total_score >= 0),
        CONSTRAINT "FK_instructor_evaluation_responses_accounts_evaluator_id" FOREIGN KEY (evaluator_id) REFERENCES identity.accounts (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_instructor_evaluation_responses_form_versions_form_version_~" FOREIGN KEY (form_version_id) REFERENCES evaluation.form_versions (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_instructor_evaluation_responses_instructor_evaluation_assig~" FOREIGN KEY (assignment_id) REFERENCES evaluation.instructor_evaluation_assignments (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_instructor_evaluation_responses_instructor_evaluation_assi~1" FOREIGN KEY (assignment_id, form_version_id) REFERENCES evaluation.instructor_evaluation_assignments (id, form_version_id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE evaluation.survey_answers (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        response_id uuid NOT NULL,
        form_version_id uuid NOT NULL,
        question_id uuid NOT NULL,
        option_id uuid,
        text_answer character varying(4000),
        numeric_answer numeric(19,4),
        CONSTRAINT "PK_survey_answers" PRIMARY KEY (id),
        CONSTRAINT ck_survey_answers_1 CHECK (num_nonnulls(option_id,text_answer,numeric_answer) = 1),
        CONSTRAINT "FK_survey_answers_answer_options_option_id_question_id" FOREIGN KEY (option_id, question_id) REFERENCES evaluation.answer_options (id, question_id) ON DELETE RESTRICT,
        CONSTRAINT "FK_survey_answers_form_versions_form_version_id" FOREIGN KEY (form_version_id) REFERENCES evaluation.form_versions (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_survey_answers_questions_question_id" FOREIGN KEY (question_id) REFERENCES evaluation.questions (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_survey_answers_questions_question_id_form_version_id" FOREIGN KEY (question_id, form_version_id) REFERENCES evaluation.questions (id, form_version_id) ON DELETE RESTRICT,
        CONSTRAINT "FK_survey_answers_survey_responses_response_id" FOREIGN KEY (response_id) REFERENCES evaluation.survey_responses (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_survey_answers_survey_responses_response_id_form_version_id" FOREIGN KEY (response_id, form_version_id) REFERENCES evaluation.survey_responses (id, form_version_id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE inventory.stock_movements (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        stock_id uuid NOT NULL,
        quantity_delta integer NOT NULL,
        movement_type character varying(32) NOT NULL,
        operation_key uuid NOT NULL,
        actor_id uuid NOT NULL,
        allocation_line_id uuid,
        sale_line_id uuid,
        amendment_id uuid,
        CONSTRAINT "PK_stock_movements" PRIMARY KEY (id),
        CONSTRAINT ck_stock_movements_1 CHECK (quantity_delta <> 0),
        CONSTRAINT ck_stock_movements_2 CHECK (num_nonnulls(allocation_line_id,sale_line_id,amendment_id) <= 1),
        CONSTRAINT "FK_stock_movements_accounts_actor_id" FOREIGN KEY (actor_id) REFERENCES identity.accounts (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_stock_movements_allocation_lines_allocation_line_id" FOREIGN KEY (allocation_line_id) REFERENCES inventory.allocation_lines (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_stock_movements_allocation_lines_allocation_line_id_stock_id" FOREIGN KEY (allocation_line_id, stock_id) REFERENCES inventory.allocation_lines (id, stock_id) ON DELETE RESTRICT,
        CONSTRAINT "FK_stock_movements_amendments_amendment_id" FOREIGN KEY (amendment_id) REFERENCES inventory.amendments (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_stock_movements_center_stock_stock_id" FOREIGN KEY (stock_id) REFERENCES inventory.center_stock (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_stock_movements_sale_lines_sale_line_id" FOREIGN KEY (sale_line_id) REFERENCES inventory.sale_lines (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_stock_movements_sale_lines_sale_line_id_stock_id" FOREIGN KEY (sale_line_id, stock_id) REFERENCES inventory.sale_lines (id, stock_id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE TABLE evaluation.instructor_evaluation_answers (
        id uuid NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        response_id uuid NOT NULL,
        form_version_id uuid NOT NULL,
        question_id uuid NOT NULL,
        option_id uuid,
        text_answer character varying(4000),
        numeric_answer numeric(19,4),
        CONSTRAINT "PK_instructor_evaluation_answers" PRIMARY KEY (id),
        CONSTRAINT ck_instructor_evaluation_answers_1 CHECK (num_nonnulls(option_id,text_answer,numeric_answer) = 1),
        CONSTRAINT "FK_instructor_evaluation_answers_answer_options_option_id_ques~" FOREIGN KEY (option_id, question_id) REFERENCES evaluation.answer_options (id, question_id) ON DELETE RESTRICT,
        CONSTRAINT "FK_instructor_evaluation_answers_form_versions_form_version_id" FOREIGN KEY (form_version_id) REFERENCES evaluation.form_versions (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_instructor_evaluation_answers_instructor_evaluation_respons~" FOREIGN KEY (response_id) REFERENCES evaluation.instructor_evaluation_responses (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_instructor_evaluation_answers_instructor_evaluation_respon~1" FOREIGN KEY (response_id, form_version_id) REFERENCES evaluation.instructor_evaluation_responses (id, form_version_id) ON DELETE RESTRICT,
        CONSTRAINT "FK_instructor_evaluation_answers_questions_question_id" FOREIGN KEY (question_id) REFERENCES evaluation.questions (id) ON DELETE RESTRICT,
        CONSTRAINT "FK_instructor_evaluation_answers_questions_question_id_form_ve~" FOREIGN KEY (question_id, form_version_id) REFERENCES evaluation.questions (id, form_version_id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_account_security_events_account_id_created_at_utc" ON identity.account_security_events (account_id, created_at_utc);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_account_states_account_id_created_at_utc" ON identity.account_states (account_id, created_at_utc);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_account_states_actor_id" ON identity.account_states (actor_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_accounts_issuer_subject" ON identity.accounts (issuer, subject);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_accounts_person_id" ON identity.accounts (person_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_activation_challenges_account_id" ON identity.activation_challenges (account_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_activation_challenges_token_digest" ON identity.activation_challenges (token_digest);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_allocation_lines_allocation_id_book_id" ON inventory.allocation_lines (allocation_id, book_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_allocation_lines_allocation_id_center_id" ON inventory.allocation_lines (allocation_id, center_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_allocation_lines_book_id" ON inventory.allocation_lines (book_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_allocation_lines_center_id" ON inventory.allocation_lines (center_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_allocation_lines_stock_id_center_id_book_id" ON inventory.allocation_lines (stock_id, center_id, book_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_allocations_allocated_by" ON inventory.allocations (allocated_by);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_allocations_center_id" ON inventory.allocations (center_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_allocations_operation_key" ON inventory.allocations (operation_key);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_allocations_request_id_center_id" ON inventory.allocations (request_id, center_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_amendments_approved_by" ON inventory.amendments (approved_by);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_amendments_operation_key" ON inventory.amendments (operation_key);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_amendments_requested_by" ON inventory.amendments (requested_by);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_amendments_sale_id" ON inventory.amendments (sale_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_annual_compensation_rules_year_currency" ON finance.annual_compensation_rules (year, currency);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_answer_options_question_id_position" ON evaluation.answer_options (question_id, position);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_application_decisions_application_id" ON people.application_decisions (application_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_application_decisions_reviewer_id" ON people.application_decisions (reviewer_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_approval_decisions_request_id" ON inventory.approval_decisions (request_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_approval_decisions_reviewer_id" ON inventory.approval_decisions (reviewer_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_bank_accounts_center_id_iban_digest" ON finance.bank_accounts (center_id, iban_digest);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_book_requests_center_id_status" ON inventory.book_requests (center_id, status);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_book_requests_requested_by" ON inventory.book_requests (requested_by);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_calendar_rule_days_rule_id_day_of_week_start_minute" ON academic.calendar_rule_days (rule_id, day_of_week, start_minute);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_calendar_rules_course_id" ON academic.calendar_rules (course_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_center_stock_book_id" ON inventory.center_stock (book_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_center_stock_center_id_book_id" ON inventory.center_stock (center_id, book_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_center_targets_center_id_year_name" ON planning.center_targets (center_id, year, name);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_class_sessions_classroom_id_starts_at" ON academic.class_sessions (classroom_id, starts_at);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_class_sessions_course_id_instructor_id" ON academic.class_sessions (course_id, instructor_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_class_sessions_course_id_starts_at" ON academic.class_sessions (course_id, starts_at);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_class_sessions_instructor_id_starts_at" ON academic.class_sessions (instructor_id, starts_at);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_classroom_availability_slots_classroom_id_starts_at" ON academic.classroom_availability_slots (classroom_id, starts_at);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_conversion_events_actor_id" ON people.conversion_events (actor_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_conversion_events_application_id" ON people.conversion_events (application_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_conversion_events_instructor_id" ON people.conversion_events (instructor_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_course_definitions_code" ON academic.course_definitions (code);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_course_definitions_edu_group_id" ON academic.course_definitions (edu_group_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_course_definitions_grading_pattern_id" ON academic.course_definitions (grading_pattern_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_course_instructors_instructor_id" ON academic.course_instructors (instructor_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_course_survey_assignments_assigned_by" ON evaluation.course_survey_assignments (assigned_by);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_course_survey_assignments_course_id" ON evaluation.course_survey_assignments (course_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_course_survey_assignments_form_version_id_course_id" ON evaluation.course_survey_assignments (form_version_id, course_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_courses_definition_id" ON academic.courses (definition_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_courses_term_id_code" ON academic.courses (term_id, code);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_discount_assignments_assigned_by" ON finance.discount_assignments (assigned_by);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_discount_assignments_import_batch_id_version_id" ON finance.discount_assignments (import_batch_id, version_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_discount_assignments_learner_id" ON finance.discount_assignments (learner_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_discount_assignments_version_id_learner_id" ON finance.discount_assignments (version_id, learner_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_discount_import_batches_requested_by" ON finance.discount_import_batches (requested_by);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_discount_import_batches_version_id_source_digest" ON finance.discount_import_batches (version_id, source_digest);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_discount_limits_version_id" ON finance.discount_limits (version_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_discount_policies_code" ON finance.discount_policies (code);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_discount_policy_versions_policy_id_version_number" ON finance.discount_policy_versions (policy_id, version_number);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_enrollments_learner_id" ON academic.enrollments (learner_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_examiner_assignments_center_id" ON people.examiner_assignments (center_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_examiner_assignments_person_id_center_id_specialty_valid_fr~" ON people.examiner_assignments (person_id, center_id, specialty, valid_from);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_external_sync_jobs_operation_key" ON integration.external_sync_jobs (operation_key);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_external_sync_jobs_status_next_attempt_at" ON integration.external_sync_jobs (status, next_attempt_at);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_form_versions_form_id_version_number" ON evaluation.form_versions (form_id, version_number);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_forms_code" ON evaluation.forms (code);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_gateway_configs_bank_account_id" ON finance.gateway_configs (bank_account_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_gateway_configs_provider_merchant_code" ON finance.gateway_configs (provider, merchant_code);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_gateway_configs_secret_ref_id" ON finance.gateway_configs (secret_ref_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_idempotency_records_scope_request_key" ON integration.idempotency_records (scope, request_key);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_inbox_messages_consumer_message_id" ON integration.inbox_messages (consumer, message_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_instructor_applications_center_id_status" ON people.instructor_applications (center_id, status);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_instructor_applications_person_id" ON people.instructor_applications (person_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_instructor_availability_slots_center_id" ON academic.instructor_availability_slots (center_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_instructor_availability_slots_instructor_id_center_id_start~" ON academic.instructor_availability_slots (instructor_id, center_id, starts_at);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_instructor_availability_slots_instructor_id_ends_at" ON academic.instructor_availability_slots (instructor_id, ends_at);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_instructor_bank_refs_instructor_id_iban_digest" ON people.instructor_bank_refs (instructor_id, iban_digest);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_instructor_evaluation_answers_form_version_id" ON evaluation.instructor_evaluation_answers (form_version_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_instructor_evaluation_answers_option_id_question_id" ON evaluation.instructor_evaluation_answers (option_id, question_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_instructor_evaluation_answers_question_id_form_version_id" ON evaluation.instructor_evaluation_answers (question_id, form_version_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_instructor_evaluation_answers_response_id_form_version_id" ON evaluation.instructor_evaluation_answers (response_id, form_version_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_instructor_evaluation_answers_response_id_question_id" ON evaluation.instructor_evaluation_answers (response_id, question_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_instructor_evaluation_assignments_assigned_by" ON evaluation.instructor_evaluation_assignments (assigned_by);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_instructor_evaluation_assignments_course_id_instructor_id" ON evaluation.instructor_evaluation_assignments (course_id, instructor_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_instructor_evaluation_assignments_form_version_id_course_id~" ON evaluation.instructor_evaluation_assignments (form_version_id, course_id, instructor_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_instructor_evaluation_assignments_instructor_id" ON evaluation.instructor_evaluation_assignments (instructor_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_instructor_evaluation_responses_assignment_id_evaluator_id" ON evaluation.instructor_evaluation_responses (assignment_id, evaluator_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_instructor_evaluation_responses_assignment_id_form_version_~" ON evaluation.instructor_evaluation_responses (assignment_id, form_version_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_instructor_evaluation_responses_evaluator_id" ON evaluation.instructor_evaluation_responses (evaluator_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_instructor_evaluation_responses_form_version_id" ON evaluation.instructor_evaluation_responses (form_version_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_instructor_profiles_computer_level_id" ON people.instructor_profiles (computer_level_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_instructor_profiles_education_id" ON people.instructor_profiles (education_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_instructor_profiles_employment_status_id" ON people.instructor_profiles (employment_status_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_instructor_profiles_job_id" ON people.instructor_profiles (job_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_instructor_profiles_person_id" ON people.instructor_profiles (person_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_learner_profiles_education_id" ON people.learner_profiles (education_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_learner_profiles_person_id" ON people.learner_profiles (person_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_learner_restrictions_category_id" ON people.learner_restrictions (category_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_learner_restrictions_learner_id_status" ON people.learner_restrictions (learner_id, status);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_learner_restrictions_requested_by" ON people.learner_restrictions (requested_by);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_notification_jobs_operation_key" ON integration.notification_jobs (operation_key);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_notification_jobs_recipient_person_id" ON integration.notification_jobs (recipient_person_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_notification_jobs_status_available_at" ON integration.notification_jobs (status, available_at);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_outbox_messages_published_at_available_at" ON integration.outbox_messages (published_at, available_at);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_payment_events_intent_id" ON finance.payment_events (intent_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_payment_events_provider_external_event_id" ON finance.payment_events (provider, external_event_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_payment_intents_operation_key" ON finance.payment_intents (operation_key);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_payment_intents_sale_id_currency" ON finance.payment_intents (sale_id, currency);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_permissions_code" ON identity.permissions (code);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_persons_national_id_digest" ON people.persons (national_id_digest);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_pos_terminals_bank_account_id" ON finance.pos_terminals (bank_account_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_pos_terminals_provider_terminal_code" ON finance.pos_terminals (provider, terminal_code);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_qualifications_education_id" ON people.qualifications (education_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_qualifications_instructor_id" ON people.qualifications (instructor_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_questions_form_version_id_position" ON evaluation.questions (form_version_id, position);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_redemption_events_assignment_id_sale_id" ON finance.redemption_events (assignment_id, sale_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_redemption_events_operation_key" ON finance.redemption_events (operation_key);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_redemption_events_sale_id" ON finance.redemption_events (sale_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_registration_links_course_id" ON academic.registration_links (course_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_registration_links_slug" ON academic.registration_links (slug);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_request_lines_book_id" ON inventory.request_lines (book_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_request_lines_request_id_book_id" ON inventory.request_lines (request_id, book_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_reservations_sale_line_id" ON inventory.reservations (sale_line_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_reservations_sale_line_id_stock_id" ON inventory.reservations (sale_line_id, stock_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_reservations_stock_id_status" ON inventory.reservations (stock_id, status);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_restriction_categories_code" ON people.restriction_categories (code);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_restriction_decisions_restriction_id" ON people.restriction_decisions (restriction_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_restriction_decisions_reviewer_id" ON people.restriction_decisions (reviewer_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_role_permissions_permission_id" ON identity.role_permissions (permission_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_role_permissions_role_id_permission_id" ON identity.role_permissions (role_id, permission_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_roles_code" ON identity.roles (code);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_sale_lines_book_id" ON inventory.sale_lines (book_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_sale_lines_center_id" ON inventory.sale_lines (center_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_sale_lines_sale_id_book_id" ON inventory.sale_lines (sale_id, book_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_sale_lines_sale_id_center_id" ON inventory.sale_lines (sale_id, center_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_sale_lines_stock_id_center_id_book_id" ON inventory.sale_lines (stock_id, center_id, book_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_sales_buyer_person_id" ON inventory.sales (buyer_person_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_sales_center_id_created_at_utc" ON inventory.sales (center_id, created_at_utc);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_sales_center_id_sale_number" ON inventory.sales (center_id, sale_number);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_sales_operation_key" ON inventory.sales (operation_key);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_sales_seller_id" ON inventory.sales (seller_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_scope_grants_account_id_revoked_at" ON identity.scope_grants (account_id, revoked_at);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_scope_grants_center_id" ON identity.scope_grants (center_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_scope_grants_granted_by" ON identity.scope_grants (granted_by);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_scope_grants_role_id" ON identity.scope_grants (role_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_scope_grants_unit_id" ON identity.scope_grants (unit_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_secret_refs_provider_secret_locator" ON integration.secret_refs (provider, secret_locator);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_session_conflicts_conflicting_session_id" ON academic.session_conflicts (conflicting_session_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_session_conflicts_resolved_by" ON academic.session_conflicts (resolved_by);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_session_conflicts_session_id_conflicting_session_id_conflic~" ON academic.session_conflicts (session_id, conflicting_session_id, conflict_type);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_sessions_account_id_revoked_at" ON identity.sessions (account_id, revoked_at);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_sessions_session_digest" ON identity.sessions (session_digest);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_stock_movements_actor_id" ON inventory.stock_movements (actor_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_stock_movements_allocation_line_id_stock_id" ON inventory.stock_movements (allocation_line_id, stock_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_stock_movements_amendment_id" ON inventory.stock_movements (amendment_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_stock_movements_operation_key" ON inventory.stock_movements (operation_key);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_stock_movements_sale_line_id_stock_id" ON inventory.stock_movements (sale_line_id, stock_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_stock_movements_stock_id_created_at_utc" ON inventory.stock_movements (stock_id, created_at_utc);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_student_profiles_learner_id" ON people.student_profiles (learner_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_survey_answers_form_version_id" ON evaluation.survey_answers (form_version_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_survey_answers_option_id_question_id" ON evaluation.survey_answers (option_id, question_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_survey_answers_question_id_form_version_id" ON evaluation.survey_answers (question_id, form_version_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_survey_answers_response_id_form_version_id" ON evaluation.survey_answers (response_id, form_version_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_survey_answers_response_id_question_id" ON evaluation.survey_answers (response_id, question_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_survey_responses_assignment_id_course_id" ON evaluation.survey_responses (assignment_id, course_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_survey_responses_assignment_id_form_version_id" ON evaluation.survey_responses (assignment_id, form_version_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_survey_responses_assignment_id_learner_id" ON evaluation.survey_responses (assignment_id, learner_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_survey_responses_course_id_learner_id" ON evaluation.survey_responses (course_id, learner_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_survey_responses_form_version_id" ON evaluation.survey_responses (form_version_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_survey_responses_learner_id" ON evaluation.survey_responses (learner_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_target_breakdowns_target_id_education_type_contract_type_de~" ON planning.target_breakdowns (target_id, education_type, contract_type, delivery_type);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_tax_brackets_rule_id_lower_bound" ON finance.tax_brackets (rule_id, lower_bound);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE UNIQUE INDEX "IX_term_schedule_links_slug" ON academic.term_schedule_links (slug);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    CREATE INDEX "IX_term_schedule_links_term_id" ON academic.term_schedule_links (term_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM phase1_data.__ef_migrations_history WHERE "MigrationId" = '20261207000003_InitialPhase1Data') THEN
    INSERT INTO phase1_data.__ef_migrations_history ("MigrationId", "ProductVersion")
    VALUES ('20261207000003_InitialPhase1Data', '11.0.0');
    END IF;
END $EF$;
COMMIT;

