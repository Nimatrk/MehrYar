DO $EFHistory$
BEGIN
    IF pg_catalog.to_regclass('catalog.__ef_migrations_history') IS NULL THEN
        BEGIN
            DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'catalog') THEN
        CREATE SCHEMA catalog;
    END IF;
END $EF$;
        EXCEPTION WHEN duplicate_schema OR duplicate_table OR duplicate_object OR unique_violation THEN
            NULL;
        END;
        PERFORM 1 FROM pg_catalog.pg_class LIMIT 1;
        BEGIN
            CREATE TABLE IF NOT EXISTS catalog.__ef_migrations_history (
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
    IF NOT EXISTS(SELECT 1 FROM catalog.__ef_migrations_history WHERE "MigrationId" = '20261207000002_InitialCatalog') THEN
        IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'catalog') THEN
            CREATE SCHEMA catalog;
        END IF;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM catalog.__ef_migrations_history WHERE "MigrationId" = '20261207000002_InitialCatalog') THEN
    CREATE SEQUENCE catalog.term_code_seq AS integer START WITH 10000 INCREMENT BY 1 MINVALUE 10000 MAXVALUE 99999 NO CYCLE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM catalog.__ef_migrations_history WHERE "MigrationId" = '20261207000002_InitialCatalog') THEN
    CREATE TABLE catalog.acquaintance_defs (
        id uuid NOT NULL,
        section character varying(100) NOT NULL,
        is_archived boolean NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        updated_at_utc timestamp with time zone,
        version uuid NOT NULL,
        name character varying(1000) NOT NULL,
        CONSTRAINT "PK_acquaintance_defs" PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM catalog.__ef_migrations_history WHERE "MigrationId" = '20261207000002_InitialCatalog') THEN
    CREATE TABLE catalog.certificate_types (
        id uuid NOT NULL,
        section character varying(100) NOT NULL,
        is_archived boolean NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        updated_at_utc timestamp with time zone,
        version uuid NOT NULL,
        name character varying(1000) NOT NULL,
        code character varying(1000),
        CONSTRAINT "PK_certificate_types" PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM catalog.__ef_migrations_history WHERE "MigrationId" = '20261207000002_InitialCatalog') THEN
    CREATE TABLE catalog.edu_groups (
        id uuid NOT NULL,
        section character varying(100) NOT NULL,
        is_archived boolean NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        updated_at_utc timestamp with time zone,
        version uuid NOT NULL,
        code character varying(1000) NOT NULL,
        name character varying(1000) NOT NULL,
        CONSTRAINT "PK_edu_groups" PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM catalog.__ef_migrations_history WHERE "MigrationId" = '20261207000002_InitialCatalog') THEN
    CREATE TABLE catalog.education_defs (
        id uuid NOT NULL,
        section character varying(100) NOT NULL,
        is_archived boolean NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        updated_at_utc timestamp with time zone,
        version uuid NOT NULL,
        name character varying(1000) NOT NULL,
        "desc" character varying(1000),
        CONSTRAINT "PK_education_defs" PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM catalog.__ef_migrations_history WHERE "MigrationId" = '20261207000002_InitialCatalog') THEN
    CREATE TABLE catalog.employment_insurance (
        id uuid NOT NULL,
        section character varying(100) NOT NULL,
        is_archived boolean NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        updated_at_utc timestamp with time zone,
        version uuid NOT NULL,
        dictname character varying(1000) NOT NULL,
        dictdesc character varying(1000),
        CONSTRAINT "PK_employment_insurance" PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM catalog.__ef_migrations_history WHERE "MigrationId" = '20261207000002_InitialCatalog') THEN
    CREATE TABLE catalog.grading_patterns (
        id uuid NOT NULL,
        section character varying(100) NOT NULL,
        is_archived boolean NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        updated_at_utc timestamp with time zone,
        version uuid NOT NULL,
        gptitle character varying(1000) NOT NULL,
        gpmax numeric(18,2) NOT NULL,
        gppass numeric(18,2) NOT NULL,
        method character varying(1000) NOT NULL,
        inputs character varying(1000),
        CONSTRAINT "PK_grading_patterns" PRIMARY KEY (id),
        CONSTRAINT ck_grading_patterns_gpmax_nonnegative CHECK (gpmax >= 0),
        CONSTRAINT ck_grading_patterns_gppass_nonnegative CHECK (gppass >= 0),
        CONSTRAINT ck_grading_patterns_pass_range CHECK (gppass <= gpmax AND gpmax > 0)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM catalog.__ef_migrations_history WHERE "MigrationId" = '20261207000002_InitialCatalog') THEN
    CREATE TABLE catalog.job_defs (
        id uuid NOT NULL,
        section character varying(100) NOT NULL,
        is_archived boolean NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        updated_at_utc timestamp with time zone,
        version uuid NOT NULL,
        name character varying(1000) NOT NULL,
        "desc" character varying(1000),
        CONSTRAINT "PK_job_defs" PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM catalog.__ef_migrations_history WHERE "MigrationId" = '20261207000002_InitialCatalog') THEN
    CREATE TABLE catalog.objection_defs (
        id uuid NOT NULL,
        section character varying(100) NOT NULL,
        is_archived boolean NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        updated_at_utc timestamp with time zone,
        version uuid NOT NULL,
        name character varying(1000) NOT NULL,
        CONSTRAINT "PK_objection_defs" PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM catalog.__ef_migrations_history WHERE "MigrationId" = '20261207000002_InitialCatalog') THEN
    CREATE TABLE catalog.terms (
        id uuid NOT NULL,
        section character varying(100) NOT NULL,
        is_archived boolean NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        updated_at_utc timestamp with time zone,
        version uuid NOT NULL,
        tcenter uuid NOT NULL,
        tyear character varying(1000) NOT NULL,
        tseason character varying(1000) NOT NULL,
        tname character varying(1000) NOT NULL,
        tlock character varying(1000),
        visible boolean NOT NULL,
        hidden boolean NOT NULL,
        term_code integer NOT NULL DEFAULT (nextval('catalog.term_code_seq')),
        CONSTRAINT "PK_terms" PRIMARY KEY (id),
        CONSTRAINT ck_terms_code_range CHECK (term_code BETWEEN 10000 AND 99999),
        CONSTRAINT "FK_terms_centers_tcenter" FOREIGN KEY (tcenter) REFERENCES organization.centers (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM catalog.__ef_migrations_history WHERE "MigrationId" = '20261207000002_InitialCatalog') THEN
    CREATE TABLE catalog.books_list (
        id uuid NOT NULL,
        section character varying(100) NOT NULL,
        is_archived boolean NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        updated_at_utc timestamp with time zone,
        version uuid NOT NULL,
        code character varying(1000) NOT NULL,
        "group" uuid,
        faname character varying(1000) NOT NULL,
        enname character varying(1000),
        type character varying(1000),
        buyprice numeric(18,2) NOT NULL,
        sellprice numeric(18,2) NOT NULL,
        CONSTRAINT "PK_books_list" PRIMARY KEY (id),
        CONSTRAINT ck_books_list_buyprice_nonnegative CHECK (buyprice >= 0),
        CONSTRAINT ck_books_list_sellprice_nonnegative CHECK (sellprice >= 0),
        CONSTRAINT "FK_books_list_edu_groups_group" FOREIGN KEY ("group") REFERENCES catalog.edu_groups (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM catalog.__ef_migrations_history WHERE "MigrationId" = '20261207000002_InitialCatalog') THEN
    CREATE UNIQUE INDEX "IX_acquaintance_defs_section_name" ON catalog.acquaintance_defs (section, name);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM catalog.__ef_migrations_history WHERE "MigrationId" = '20261207000002_InitialCatalog') THEN
    CREATE UNIQUE INDEX "IX_books_list_code" ON catalog.books_list (code);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM catalog.__ef_migrations_history WHERE "MigrationId" = '20261207000002_InitialCatalog') THEN
    CREATE INDEX "IX_books_list_group" ON catalog.books_list ("group");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM catalog.__ef_migrations_history WHERE "MigrationId" = '20261207000002_InitialCatalog') THEN
    CREATE UNIQUE INDEX "IX_certificate_types_section_name" ON catalog.certificate_types (section, name);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM catalog.__ef_migrations_history WHERE "MigrationId" = '20261207000002_InitialCatalog') THEN
    CREATE UNIQUE INDEX "IX_edu_groups_code" ON catalog.edu_groups (code);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM catalog.__ef_migrations_history WHERE "MigrationId" = '20261207000002_InitialCatalog') THEN
    CREATE UNIQUE INDEX "IX_education_defs_section_name" ON catalog.education_defs (section, name);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM catalog.__ef_migrations_history WHERE "MigrationId" = '20261207000002_InitialCatalog') THEN
    CREATE UNIQUE INDEX "IX_employment_insurance_section_dictname" ON catalog.employment_insurance (section, dictname);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM catalog.__ef_migrations_history WHERE "MigrationId" = '20261207000002_InitialCatalog') THEN
    CREATE UNIQUE INDEX "IX_job_defs_section_name" ON catalog.job_defs (section, name);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM catalog.__ef_migrations_history WHERE "MigrationId" = '20261207000002_InitialCatalog') THEN
    CREATE UNIQUE INDEX "IX_objection_defs_section_name" ON catalog.objection_defs (section, name);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM catalog.__ef_migrations_history WHERE "MigrationId" = '20261207000002_InitialCatalog') THEN
    CREATE UNIQUE INDEX "IX_terms_tcenter_tyear_tseason_tname" ON catalog.terms (tcenter, tyear, tseason, tname);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM catalog.__ef_migrations_history WHERE "MigrationId" = '20261207000002_InitialCatalog') THEN
    CREATE UNIQUE INDEX "IX_terms_term_code" ON catalog.terms (term_code);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM catalog.__ef_migrations_history WHERE "MigrationId" = '20261207000002_InitialCatalog') THEN
    INSERT INTO catalog.__ef_migrations_history ("MigrationId", "ProductVersion")
    VALUES ('20261207000002_InitialCatalog', '11.0.0');
    END IF;
END $EF$;
COMMIT;

