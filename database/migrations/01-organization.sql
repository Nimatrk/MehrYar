DO $EFHistory$
BEGIN
    IF pg_catalog.to_regclass('organization.__ef_migrations_history') IS NULL THEN
        BEGIN
            DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'organization') THEN
        CREATE SCHEMA organization;
    END IF;
END $EF$;
        EXCEPTION WHEN duplicate_schema OR duplicate_table OR duplicate_object OR unique_violation THEN
            NULL;
        END;
        PERFORM 1 FROM pg_catalog.pg_class LIMIT 1;
        BEGIN
            CREATE TABLE IF NOT EXISTS organization.__ef_migrations_history (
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
    IF NOT EXISTS(SELECT 1 FROM organization.__ef_migrations_history WHERE "MigrationId" = '20261205070312_InitialOrganizationDelivery') THEN
        IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'organization') THEN
            CREATE SCHEMA organization;
        END IF;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM organization.__ef_migrations_history WHERE "MigrationId" = '20261205070312_InitialOrganizationDelivery') THEN
    CREATE TABLE organization.units (
        id uuid NOT NULL,
        name character varying(200) NOT NULL,
        head_name character varying(150) NOT NULL,
        economic_id character varying(32) NOT NULL,
        phone character varying(30) NOT NULL,
        fax character varying(30),
        postal_code character varying(10),
        email character varying(254),
        website character varying(500),
        social_links character varying(1000),
        address character varying(1000),
        is_active boolean NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        updated_at_utc timestamp with time zone,
        CONSTRAINT "PK_units" PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM organization.__ef_migrations_history WHERE "MigrationId" = '20261205070312_InitialOrganizationDelivery') THEN
    CREATE TABLE organization.centers (
        id uuid NOT NULL,
        unit_id uuid NOT NULL,
        name character varying(200) NOT NULL,
        manager_name character varying(150) NOT NULL,
        manager_phone character varying(30) NOT NULL,
        phone character varying(100) NOT NULL,
        fax character varying(30),
        email character varying(254),
        social_links character varying(1000),
        address character varying(1000),
        is_active boolean NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        updated_at_utc timestamp with time zone,
        CONSTRAINT "PK_centers" PRIMARY KEY (id),
        CONSTRAINT "FK_centers_units_unit_id" FOREIGN KEY (unit_id) REFERENCES organization.units (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM organization.__ef_migrations_history WHERE "MigrationId" = '20261205070312_InitialOrganizationDelivery') THEN
    CREATE TABLE organization.buildings (
        id uuid NOT NULL,
        center_id uuid NOT NULL,
        name character varying(200) NOT NULL,
        ownership character varying(30) NOT NULL,
        ownership_notes character varying(500),
        phone character varying(30),
        fax character varying(30),
        postal_code character varying(10),
        street_number character varying(30),
        map_coordinates character varying(100),
        address character varying(1000),
        is_active boolean NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        updated_at_utc timestamp with time zone,
        CONSTRAINT "PK_buildings" PRIMARY KEY (id),
        CONSTRAINT "FK_buildings_centers_center_id" FOREIGN KEY (center_id) REFERENCES organization.centers (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM organization.__ef_migrations_history WHERE "MigrationId" = '20261205070312_InitialOrganizationDelivery') THEN
    CREATE TABLE organization.classrooms (
        id uuid NOT NULL,
        building_id uuid NOT NULL,
        name character varying(200) NOT NULL,
        classroom_type character varying(30) NOT NULL,
        floor integer NOT NULL,
        capacity integer NOT NULL,
        extra_seats integer,
        board_type character varying(80),
        board_size character varying(100),
        projector character varying(100),
        cooling character varying(80),
        heating character varying(80),
        tv_count integer,
        tv_inches integer,
        computer_count integer,
        computer_specs character varying(500),
        conference_capacity integer,
        equipment_notes character varying(1000),
        availability_notes character varying(1000),
        is_active boolean NOT NULL,
        created_at_utc timestamp with time zone NOT NULL,
        updated_at_utc timestamp with time zone,
        CONSTRAINT "PK_classrooms" PRIMARY KEY (id),
        CONSTRAINT "FK_classrooms_buildings_building_id" FOREIGN KEY (building_id) REFERENCES organization.buildings (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM organization.__ef_migrations_history WHERE "MigrationId" = '20261205070312_InitialOrganizationDelivery') THEN
    CREATE INDEX "IX_buildings_center_id" ON organization.buildings (center_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM organization.__ef_migrations_history WHERE "MigrationId" = '20261205070312_InitialOrganizationDelivery') THEN
    CREATE INDEX "IX_buildings_name" ON organization.buildings (name);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM organization.__ef_migrations_history WHERE "MigrationId" = '20261205070312_InitialOrganizationDelivery') THEN
    CREATE INDEX "IX_centers_name" ON organization.centers (name);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM organization.__ef_migrations_history WHERE "MigrationId" = '20261205070312_InitialOrganizationDelivery') THEN
    CREATE INDEX "IX_centers_unit_id" ON organization.centers (unit_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM organization.__ef_migrations_history WHERE "MigrationId" = '20261205070312_InitialOrganizationDelivery') THEN
    CREATE INDEX "IX_classrooms_building_id" ON organization.classrooms (building_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM organization.__ef_migrations_history WHERE "MigrationId" = '20261205070312_InitialOrganizationDelivery') THEN
    CREATE INDEX "IX_classrooms_name" ON organization.classrooms (name);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM organization.__ef_migrations_history WHERE "MigrationId" = '20261205070312_InitialOrganizationDelivery') THEN
    CREATE INDEX "IX_units_name" ON organization.units (name);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM organization.__ef_migrations_history WHERE "MigrationId" = '20261205070312_InitialOrganizationDelivery') THEN
    INSERT INTO organization.__ef_migrations_history ("MigrationId", "ProductVersion")
    VALUES ('20261205070312_InitialOrganizationDelivery', '11.0.0');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM organization.__ef_migrations_history WHERE "MigrationId" = '20261207000001_ReleaseAudit') THEN
        IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'audit') THEN
            CREATE SCHEMA audit;
        END IF;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM organization.__ef_migrations_history WHERE "MigrationId" = '20261207000001_ReleaseAudit') THEN
    CREATE TABLE audit.events (
        "Id" uuid NOT NULL,
        "Actor" character varying(100) NOT NULL,
        "EntityType" character varying(100) NOT NULL,
        "EntityId" uuid NOT NULL,
        "Operation" character varying(20) NOT NULL,
        "OccurredAtUtc" timestamp with time zone NOT NULL,
        "RequestId" character varying(100) NOT NULL,
        CONSTRAINT "PK_events" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM organization.__ef_migrations_history WHERE "MigrationId" = '20261207000001_ReleaseAudit') THEN
    CREATE INDEX "IX_events_EntityType_EntityId_OccurredAtUtc" ON audit.events ("EntityType", "EntityId", "OccurredAtUtc");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM organization.__ef_migrations_history WHERE "MigrationId" = '20261207000001_ReleaseAudit') THEN
    INSERT INTO organization.__ef_migrations_history ("MigrationId", "ProductVersion")
    VALUES ('20261207000001_ReleaseAudit', '11.0.0');
    END IF;
END $EF$;
COMMIT;

