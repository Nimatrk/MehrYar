using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MehrYar.Api.Modules.Phase1Data.Migrations;

/// <inheritdoc />
public partial class _20261207000003_InitialPhase1Data : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "identity");

        migrationBuilder.EnsureSchema(
            name: "inventory");

        migrationBuilder.EnsureSchema(
            name: "finance");

        migrationBuilder.EnsureSchema(
            name: "evaluation");

        migrationBuilder.EnsureSchema(
            name: "people");

        migrationBuilder.EnsureSchema(
            name: "academic");

        migrationBuilder.EnsureSchema(
            name: "planning");

        migrationBuilder.EnsureSchema(
            name: "integration");

        migrationBuilder.CreateTable(
            name: "annual_compensation_rules",
            schema: "finance",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                year = table.Column<int>(type: "integer", nullable: false),
                monthly_salary = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                tax_exemption = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_annual_compensation_rules", x => x.id);
                table.CheckConstraint("ck_annual_compensation_rules_1", "year > 0");
                table.CheckConstraint("ck_annual_compensation_rules_2", "monthly_salary >= 0");
                table.CheckConstraint("ck_annual_compensation_rules_3", "tax_exemption >= 0");
            });

        migrationBuilder.CreateTable(
            name: "bank_accounts",
            schema: "finance",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                center_id = table.Column<Guid>(type: "uuid", nullable: false),
                account_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                usage = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                iban_ciphertext = table.Column<byte[]>(type: "bytea", nullable: false),
                iban_digest = table.Column<byte[]>(type: "bytea", nullable: false),
                account_number_ciphertext = table.Column<byte[]>(type: "bytea", nullable: true),
                card_number_ciphertext = table.Column<byte[]>(type: "bytea", nullable: true),
                bank_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                branch = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                is_active = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_bank_accounts", x => x.id);
                table.CheckConstraint("ck_bank_accounts_1", "length(iban_digest) = 32");
                table.ForeignKey(
                    name: "FK_bank_accounts_centers_center_id",
                    column: x => x.center_id,
                    principalSchema: "organization",
                    principalTable: "centers",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "center_stock",
            schema: "inventory",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                center_id = table.Column<Guid>(type: "uuid", nullable: false),
                book_id = table.Column<Guid>(type: "uuid", nullable: false),
                on_hand = table.Column<int>(type: "integer", nullable: false),
                reserved = table.Column<int>(type: "integer", nullable: false),
                reorder_level = table.Column<int>(type: "integer", nullable: false),
                version = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_center_stock", x => x.id);
                table.UniqueConstraint("AK_center_stock_id_center_id_book_id", x => new { x.id, x.center_id, x.book_id });
                table.CheckConstraint("ck_center_stock_1", "on_hand >= 0");
                table.CheckConstraint("ck_center_stock_2", "reserved >= 0");
                table.CheckConstraint("ck_center_stock_3", "reserved <= on_hand");
                table.CheckConstraint("ck_center_stock_4", "reorder_level >= 0");
                table.ForeignKey(
                    name: "FK_center_stock_books_list_book_id",
                    column: x => x.book_id,
                    principalSchema: "catalog",
                    principalTable: "books_list",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_center_stock_centers_center_id",
                    column: x => x.center_id,
                    principalSchema: "organization",
                    principalTable: "centers",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "center_targets",
            schema: "planning",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                center_id = table.Column<Guid>(type: "uuid", nullable: false),
                year = table.Column<int>(type: "integer", nullable: false),
                name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                target_total = table.Column<int>(type: "integer", nullable: false),
                student_growth_pct = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                income_growth_pct = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_center_targets", x => x.id);
                table.CheckConstraint("ck_center_targets_1", "year > 0");
                table.CheckConstraint("ck_center_targets_2", "target_total >= 0");
                table.ForeignKey(
                    name: "FK_center_targets_centers_center_id",
                    column: x => x.center_id,
                    principalSchema: "organization",
                    principalTable: "centers",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "classroom_availability_slots",
            schema: "academic",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                classroom_id = table.Column<Guid>(type: "uuid", nullable: false),
                starts_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ends_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                available = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_classroom_availability_slots", x => x.id);
                table.CheckConstraint("ck_classroom_availability_slots_1", "ends_at > starts_at");
                table.ForeignKey(
                    name: "FK_classroom_availability_slots_classrooms_classroom_id",
                    column: x => x.classroom_id,
                    principalSchema: "organization",
                    principalTable: "classrooms",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "course_definitions",
            schema: "academic",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                edu_group_id = table.Column<Guid>(type: "uuid", nullable: false),
                code = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                grading_pattern_id = table.Column<Guid>(type: "uuid", nullable: true),
                is_active = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_course_definitions", x => x.id);
                table.ForeignKey(
                    name: "FK_course_definitions_edu_groups_edu_group_id",
                    column: x => x.edu_group_id,
                    principalSchema: "catalog",
                    principalTable: "edu_groups",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_course_definitions_grading_patterns_grading_pattern_id",
                    column: x => x.grading_pattern_id,
                    principalSchema: "catalog",
                    principalTable: "grading_patterns",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "discount_policies",
            schema: "finance",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                code = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                is_active = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_discount_policies", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "external_sync_jobs",
            schema: "integration",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                provider = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                entity_type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                entity_id = table.Column<Guid>(type: "uuid", nullable: false),
                operation_key = table.Column<Guid>(type: "uuid", nullable: false),
                status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                attempts = table.Column<int>(type: "integer", nullable: false),
                next_attempt_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                external_reference = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_external_sync_jobs", x => x.id);
                table.CheckConstraint("ck_external_sync_jobs_1", "attempts >= 0");
            });

        migrationBuilder.CreateTable(
            name: "forms",
            schema: "evaluation",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                code = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                form_type = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                is_active = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_forms", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "idempotency_records",
            schema: "integration",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                scope = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                request_key = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                request_digest = table.Column<byte[]>(type: "bytea", nullable: false),
                resource_id = table.Column<Guid>(type: "uuid", nullable: true),
                expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_idempotency_records", x => x.id);
                table.CheckConstraint("ck_idempotency_records_1", "length(request_digest) = 32");
                table.CheckConstraint("ck_idempotency_records_2", "expires_at > created_at_utc");
            });

        migrationBuilder.CreateTable(
            name: "inbox_messages",
            schema: "integration",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                consumer = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                message_id = table.Column<Guid>(type: "uuid", nullable: false),
                processed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_inbox_messages", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "outbox_messages",
            schema: "integration",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                event_type = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                aggregate_id = table.Column<Guid>(type: "uuid", nullable: false),
                payload = table.Column<string>(type: "character varying(16000)", maxLength: 16000, nullable: false),
                occurred_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                available_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                published_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                attempts = table.Column<int>(type: "integer", nullable: false),
                last_error_code = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_outbox_messages", x => x.id);
                table.CheckConstraint("ck_outbox_messages_1", "attempts >= 0");
            });

        migrationBuilder.CreateTable(
            name: "permissions",
            schema: "identity",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                code = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_permissions", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "persons",
            schema: "people",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                national_id_digest = table.Column<byte[]>(type: "bytea", nullable: true),
                national_id_ciphertext = table.Column<byte[]>(type: "bytea", nullable: true),
                full_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                father_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                mobile_ciphertext = table.Column<byte[]>(type: "bytea", nullable: true),
                email_ciphertext = table.Column<byte[]>(type: "bytea", nullable: true),
                birth_date_ciphertext = table.Column<byte[]>(type: "bytea", nullable: true),
                gender = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                marital_status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                is_active = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_persons", x => x.id);
                table.CheckConstraint("ck_persons_1", "length(national_id_digest) = 32");
            });

        migrationBuilder.CreateTable(
            name: "restriction_categories",
            schema: "people",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                code = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                is_active = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_restriction_categories", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "roles",
            schema: "identity",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                code = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                is_active = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_roles", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "secret_refs",
            schema: "integration",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                provider = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                secret_locator = table.Column<string>(type: "character varying(400)", maxLength: 400, nullable: false),
                version = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: true),
                revoked_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_secret_refs", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "term_schedule_links",
            schema: "academic",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                term_id = table.Column<Guid>(type: "uuid", nullable: false),
                slug = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                published_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                revoked_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_term_schedule_links", x => x.id);
                table.ForeignKey(
                    name: "FK_term_schedule_links_terms_term_id",
                    column: x => x.term_id,
                    principalSchema: "catalog",
                    principalTable: "terms",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "tax_brackets",
            schema: "finance",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                rule_id = table.Column<Guid>(type: "uuid", nullable: false),
                lower_bound = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                upper_bound = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: true),
                rate = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_tax_brackets", x => x.id);
                table.CheckConstraint("ck_tax_brackets_1", "lower_bound >= 0");
                table.CheckConstraint("ck_tax_brackets_2", "upper_bound IS NULL OR upper_bound > lower_bound");
                table.CheckConstraint("ck_tax_brackets_3", "rate BETWEEN 0 AND 100");
                table.ForeignKey(
                    name: "FK_tax_brackets_annual_compensation_rules_rule_id",
                    column: x => x.rule_id,
                    principalSchema: "finance",
                    principalTable: "annual_compensation_rules",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "pos_terminals",
            schema: "finance",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                bank_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                provider = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                terminal_code = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                serial_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                connection_type = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                is_active = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_pos_terminals", x => x.id);
                table.ForeignKey(
                    name: "FK_pos_terminals_bank_accounts_bank_account_id",
                    column: x => x.bank_account_id,
                    principalSchema: "finance",
                    principalTable: "bank_accounts",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "target_breakdowns",
            schema: "planning",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                target_id = table.Column<Guid>(type: "uuid", nullable: false),
                education_type = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                contract_type = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                delivery_type = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                target_count = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_target_breakdowns", x => x.id);
                table.CheckConstraint("ck_target_breakdowns_1", "target_count >= 0");
                table.ForeignKey(
                    name: "FK_target_breakdowns_center_targets_target_id",
                    column: x => x.target_id,
                    principalSchema: "planning",
                    principalTable: "center_targets",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "courses",
            schema: "academic",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                definition_id = table.Column<Guid>(type: "uuid", nullable: false),
                term_id = table.Column<Guid>(type: "uuid", nullable: false),
                code = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                capacity = table.Column<int>(type: "integer", nullable: false),
                status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_courses", x => x.id);
                table.CheckConstraint("ck_courses_1", "capacity > 0");
                table.CheckConstraint("ck_courses_2", "status IN ('draft','published','confirmed','closed','cancelled')");
                table.ForeignKey(
                    name: "FK_courses_course_definitions_definition_id",
                    column: x => x.definition_id,
                    principalSchema: "academic",
                    principalTable: "course_definitions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_courses_terms_term_id",
                    column: x => x.term_id,
                    principalSchema: "catalog",
                    principalTable: "terms",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "discount_policy_versions",
            schema: "finance",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                policy_id = table.Column<Guid>(type: "uuid", nullable: false),
                version_number = table.Column<int>(type: "integer", nullable: false),
                discount_type = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                general_value = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                special_value = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: true),
                currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                stackable = table.Column<bool>(type: "boolean", nullable: false),
                starts_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                ends_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_discount_policy_versions", x => x.id);
                table.CheckConstraint("ck_discount_policy_versions_1", "version_number > 0");
                table.CheckConstraint("ck_discount_policy_versions_2", "general_value >= 0");
                table.CheckConstraint("ck_discount_policy_versions_3", "special_value IS NULL OR special_value >= 0");
                table.CheckConstraint("ck_discount_policy_versions_4", "discount_type IN ('fixed','percent')");
                table.CheckConstraint("ck_discount_policy_versions_5", "discount_type <> 'percent' OR (general_value <= 100 AND (special_value IS NULL OR special_value <= 100))");
                table.CheckConstraint("ck_discount_policy_versions_6", "discount_type <> 'fixed' OR currency IS NOT NULL");
                table.CheckConstraint("ck_discount_policy_versions_7", "ends_at IS NULL OR starts_at IS NULL OR ends_at > starts_at");
                table.ForeignKey(
                    name: "FK_discount_policy_versions_discount_policies_policy_id",
                    column: x => x.policy_id,
                    principalSchema: "finance",
                    principalTable: "discount_policies",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "form_versions",
            schema: "evaluation",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                form_id = table.Column<Guid>(type: "uuid", nullable: false),
                version_number = table.Column<int>(type: "integer", nullable: false),
                max_score = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                min_pass = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                published_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_form_versions", x => x.id);
                table.CheckConstraint("ck_form_versions_1", "version_number > 0");
                table.CheckConstraint("ck_form_versions_2", "max_score > 0");
                table.CheckConstraint("ck_form_versions_3", "min_pass BETWEEN 0 AND max_score");
                table.CheckConstraint("ck_form_versions_4", "status IN ('draft','published','retired')");
                table.ForeignKey(
                    name: "FK_form_versions_forms_form_id",
                    column: x => x.form_id,
                    principalSchema: "evaluation",
                    principalTable: "forms",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "accounts",
            schema: "identity",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                person_id = table.Column<Guid>(type: "uuid", nullable: false),
                issuer = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                subject = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                last_login_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                revoked_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_accounts", x => x.id);
                table.CheckConstraint("ck_accounts_1", "status IN ('pending','active','suspended','revoked')");
                table.ForeignKey(
                    name: "FK_accounts_persons_person_id",
                    column: x => x.person_id,
                    principalSchema: "people",
                    principalTable: "persons",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "examiner_assignments",
            schema: "people",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                person_id = table.Column<Guid>(type: "uuid", nullable: false),
                center_id = table.Column<Guid>(type: "uuid", nullable: false),
                specialty = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                valid_from = table.Column<DateOnly>(type: "date", nullable: false),
                valid_until = table.Column<DateOnly>(type: "date", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_examiner_assignments", x => x.id);
                table.CheckConstraint("ck_examiner_assignments_1", "valid_until IS NULL OR valid_until >= valid_from");
                table.ForeignKey(
                    name: "FK_examiner_assignments_centers_center_id",
                    column: x => x.center_id,
                    principalSchema: "organization",
                    principalTable: "centers",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_examiner_assignments_persons_person_id",
                    column: x => x.person_id,
                    principalSchema: "people",
                    principalTable: "persons",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "instructor_applications",
            schema: "people",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                person_id = table.Column<Guid>(type: "uuid", nullable: false),
                center_id = table.Column<Guid>(type: "uuid", nullable: false),
                submitted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                note = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_instructor_applications", x => x.id);
                table.CheckConstraint("ck_instructor_applications_1", "status IN ('pending','approved','rejected','withdrawn')");
                table.ForeignKey(
                    name: "FK_instructor_applications_centers_center_id",
                    column: x => x.center_id,
                    principalSchema: "organization",
                    principalTable: "centers",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_instructor_applications_persons_person_id",
                    column: x => x.person_id,
                    principalSchema: "people",
                    principalTable: "persons",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "instructor_profiles",
            schema: "people",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                person_id = table.Column<Guid>(type: "uuid", nullable: false),
                education_id = table.Column<Guid>(type: "uuid", nullable: true),
                major = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                university = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                english_level = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: true),
                job_id = table.Column<Guid>(type: "uuid", nullable: true),
                employment_status_id = table.Column<Guid>(type: "uuid", nullable: true),
                computer_level_id = table.Column<Guid>(type: "uuid", nullable: true),
                financial_file_status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                start_date = table.Column<DateOnly>(type: "date", nullable: true),
                website = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                skills = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_instructor_profiles", x => x.id);
                table.CheckConstraint("ck_instructor_profiles_1", "status IN ('pending','active','inactive')");
                table.ForeignKey(
                    name: "FK_instructor_profiles_acquaintance_defs_computer_level_id",
                    column: x => x.computer_level_id,
                    principalSchema: "catalog",
                    principalTable: "acquaintance_defs",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_instructor_profiles_education_defs_education_id",
                    column: x => x.education_id,
                    principalSchema: "catalog",
                    principalTable: "education_defs",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_instructor_profiles_job_defs_employment_status_id",
                    column: x => x.employment_status_id,
                    principalSchema: "catalog",
                    principalTable: "job_defs",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_instructor_profiles_job_defs_job_id",
                    column: x => x.job_id,
                    principalSchema: "catalog",
                    principalTable: "job_defs",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_instructor_profiles_persons_person_id",
                    column: x => x.person_id,
                    principalSchema: "people",
                    principalTable: "persons",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "learner_profiles",
            schema: "people",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                person_id = table.Column<Guid>(type: "uuid", nullable: false),
                education_id = table.Column<Guid>(type: "uuid", nullable: true),
                status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_learner_profiles", x => x.id);
                table.CheckConstraint("ck_learner_profiles_1", "status IN ('pending','active','inactive')");
                table.ForeignKey(
                    name: "FK_learner_profiles_education_defs_education_id",
                    column: x => x.education_id,
                    principalSchema: "catalog",
                    principalTable: "education_defs",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_learner_profiles_persons_person_id",
                    column: x => x.person_id,
                    principalSchema: "people",
                    principalTable: "persons",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "notification_jobs",
            schema: "integration",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                recipient_person_id = table.Column<Guid>(type: "uuid", nullable: false),
                channel = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                template_code = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                operation_key = table.Column<Guid>(type: "uuid", nullable: false),
                available_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                sent_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                attempts = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_notification_jobs", x => x.id);
                table.CheckConstraint("ck_notification_jobs_1", "attempts >= 0");
                table.ForeignKey(
                    name: "FK_notification_jobs_persons_recipient_person_id",
                    column: x => x.recipient_person_id,
                    principalSchema: "people",
                    principalTable: "persons",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "role_permissions",
            schema: "identity",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                role_id = table.Column<Guid>(type: "uuid", nullable: false),
                permission_id = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_role_permissions", x => x.id);
                table.ForeignKey(
                    name: "FK_role_permissions_permissions_permission_id",
                    column: x => x.permission_id,
                    principalSchema: "identity",
                    principalTable: "permissions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_role_permissions_roles_role_id",
                    column: x => x.role_id,
                    principalSchema: "identity",
                    principalTable: "roles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "gateway_configs",
            schema: "finance",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                bank_account_id = table.Column<Guid>(type: "uuid", nullable: false),
                provider = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                merchant_code = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                secret_ref_id = table.Column<Guid>(type: "uuid", nullable: false),
                is_active = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_gateway_configs", x => x.id);
                table.ForeignKey(
                    name: "FK_gateway_configs_bank_accounts_bank_account_id",
                    column: x => x.bank_account_id,
                    principalSchema: "finance",
                    principalTable: "bank_accounts",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_gateway_configs_secret_refs_secret_ref_id",
                    column: x => x.secret_ref_id,
                    principalSchema: "integration",
                    principalTable: "secret_refs",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "calendar_rules",
            schema: "academic",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                course_id = table.Column<Guid>(type: "uuid", nullable: false),
                start_date = table.Column<DateOnly>(type: "date", nullable: false),
                session_count = table.Column<int>(type: "integer", nullable: false),
                include_fridays = table.Column<bool>(type: "boolean", nullable: false),
                timezone = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_calendar_rules", x => x.id);
                table.CheckConstraint("ck_calendar_rules_1", "session_count > 0");
                table.ForeignKey(
                    name: "FK_calendar_rules_courses_course_id",
                    column: x => x.course_id,
                    principalSchema: "academic",
                    principalTable: "courses",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "registration_links",
            schema: "academic",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                course_id = table.Column<Guid>(type: "uuid", nullable: false),
                slug = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                revoked_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                published_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_registration_links", x => x.id);
                table.ForeignKey(
                    name: "FK_registration_links_courses_course_id",
                    column: x => x.course_id,
                    principalSchema: "academic",
                    principalTable: "courses",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "discount_limits",
            schema: "finance",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                version_id = table.Column<Guid>(type: "uuid", nullable: false),
                total_uses = table.Column<int>(type: "integer", nullable: true),
                per_person_uses = table.Column<int>(type: "integer", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_discount_limits", x => x.id);
                table.CheckConstraint("ck_discount_limits_1", "total_uses IS NULL OR total_uses > 0");
                table.CheckConstraint("ck_discount_limits_2", "per_person_uses IS NULL OR per_person_uses > 0");
                table.ForeignKey(
                    name: "FK_discount_limits_discount_policy_versions_version_id",
                    column: x => x.version_id,
                    principalSchema: "finance",
                    principalTable: "discount_policy_versions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "questions",
            schema: "evaluation",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                form_version_id = table.Column<Guid>(type: "uuid", nullable: false),
                position = table.Column<int>(type: "integer", nullable: false),
                prompt = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                question_type = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                weight = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                required = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_questions", x => x.id);
                table.UniqueConstraint("AK_questions_id_form_version_id", x => new { x.id, x.form_version_id });
                table.CheckConstraint("ck_questions_1", "position > 0");
                table.CheckConstraint("ck_questions_2", "weight >= 0");
                table.ForeignKey(
                    name: "FK_questions_form_versions_form_version_id",
                    column: x => x.form_version_id,
                    principalSchema: "evaluation",
                    principalTable: "form_versions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "account_security_events",
            schema: "identity",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                account_id = table.Column<Guid>(type: "uuid", nullable: true),
                event_type = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                correlation_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                outcome = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_account_security_events", x => x.id);
                table.ForeignKey(
                    name: "FK_account_security_events_accounts_account_id",
                    column: x => x.account_id,
                    principalSchema: "identity",
                    principalTable: "accounts",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "account_states",
            schema: "identity",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                account_id = table.Column<Guid>(type: "uuid", nullable: false),
                actor_id = table.Column<Guid>(type: "uuid", nullable: false),
                previous_status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                new_status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_account_states", x => x.id);
                table.CheckConstraint("ck_account_states_1", "new_status IN ('pending','active','suspended','revoked')");
                table.ForeignKey(
                    name: "FK_account_states_accounts_account_id",
                    column: x => x.account_id,
                    principalSchema: "identity",
                    principalTable: "accounts",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_account_states_accounts_actor_id",
                    column: x => x.actor_id,
                    principalSchema: "identity",
                    principalTable: "accounts",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "activation_challenges",
            schema: "identity",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                account_id = table.Column<Guid>(type: "uuid", nullable: false),
                purpose = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                token_digest = table.Column<byte[]>(type: "bytea", nullable: false),
                expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                consumed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                attempt_count = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_activation_challenges", x => x.id);
                table.CheckConstraint("ck_activation_challenges_1", "length(token_digest) = 32");
                table.CheckConstraint("ck_activation_challenges_2", "expires_at > created_at_utc");
                table.CheckConstraint("ck_activation_challenges_3", "attempt_count >= 0");
                table.ForeignKey(
                    name: "FK_activation_challenges_accounts_account_id",
                    column: x => x.account_id,
                    principalSchema: "identity",
                    principalTable: "accounts",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "book_requests",
            schema: "inventory",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                center_id = table.Column<Guid>(type: "uuid", nullable: false),
                requested_by = table.Column<Guid>(type: "uuid", nullable: false),
                note = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_book_requests", x => x.id);
                table.UniqueConstraint("AK_book_requests_id_center_id", x => new { x.id, x.center_id });
                table.CheckConstraint("ck_book_requests_1", "status IN ('draft','submitted','approved','rejected','fulfilled','cancelled')");
                table.ForeignKey(
                    name: "FK_book_requests_accounts_requested_by",
                    column: x => x.requested_by,
                    principalSchema: "identity",
                    principalTable: "accounts",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_book_requests_centers_center_id",
                    column: x => x.center_id,
                    principalSchema: "organization",
                    principalTable: "centers",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "course_survey_assignments",
            schema: "evaluation",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                form_version_id = table.Column<Guid>(type: "uuid", nullable: false),
                course_id = table.Column<Guid>(type: "uuid", nullable: false),
                assigned_by = table.Column<Guid>(type: "uuid", nullable: false),
                opens_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                closes_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_course_survey_assignments", x => x.id);
                table.UniqueConstraint("AK_course_survey_assignments_id_course_id", x => new { x.id, x.course_id });
                table.UniqueConstraint("AK_course_survey_assignments_id_form_version_id", x => new { x.id, x.form_version_id });
                table.CheckConstraint("ck_course_survey_assignments_1", "closes_at > opens_at");
                table.ForeignKey(
                    name: "FK_course_survey_assignments_accounts_assigned_by",
                    column: x => x.assigned_by,
                    principalSchema: "identity",
                    principalTable: "accounts",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_course_survey_assignments_courses_course_id",
                    column: x => x.course_id,
                    principalSchema: "academic",
                    principalTable: "courses",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_course_survey_assignments_form_versions_form_version_id",
                    column: x => x.form_version_id,
                    principalSchema: "evaluation",
                    principalTable: "form_versions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "discount_import_batches",
            schema: "finance",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                version_id = table.Column<Guid>(type: "uuid", nullable: false),
                requested_by = table.Column<Guid>(type: "uuid", nullable: false),
                source_digest = table.Column<byte[]>(type: "bytea", nullable: false),
                status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_discount_import_batches", x => x.id);
                table.UniqueConstraint("AK_discount_import_batches_id_version_id", x => new { x.id, x.version_id });
                table.CheckConstraint("ck_discount_import_batches_1", "length(source_digest) = 32");
                table.ForeignKey(
                    name: "FK_discount_import_batches_accounts_requested_by",
                    column: x => x.requested_by,
                    principalSchema: "identity",
                    principalTable: "accounts",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_discount_import_batches_discount_policy_versions_version_id",
                    column: x => x.version_id,
                    principalSchema: "finance",
                    principalTable: "discount_policy_versions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "sales",
            schema: "inventory",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                center_id = table.Column<Guid>(type: "uuid", nullable: false),
                buyer_person_id = table.Column<Guid>(type: "uuid", nullable: false),
                seller_id = table.Column<Guid>(type: "uuid", nullable: false),
                sale_number = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                operation_key = table.Column<Guid>(type: "uuid", nullable: false),
                completed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_sales", x => x.id);
                table.UniqueConstraint("AK_sales_id_center_id", x => new { x.id, x.center_id });
                table.UniqueConstraint("AK_sales_id_currency", x => new { x.id, x.currency });
                table.CheckConstraint("ck_sales_1", "status IN ('pending','paid','cancelled','amended')");
                table.ForeignKey(
                    name: "FK_sales_accounts_seller_id",
                    column: x => x.seller_id,
                    principalSchema: "identity",
                    principalTable: "accounts",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_sales_centers_center_id",
                    column: x => x.center_id,
                    principalSchema: "organization",
                    principalTable: "centers",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_sales_persons_buyer_person_id",
                    column: x => x.buyer_person_id,
                    principalSchema: "people",
                    principalTable: "persons",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "scope_grants",
            schema: "identity",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                account_id = table.Column<Guid>(type: "uuid", nullable: false),
                role_id = table.Column<Guid>(type: "uuid", nullable: false),
                unit_id = table.Column<Guid>(type: "uuid", nullable: true),
                center_id = table.Column<Guid>(type: "uuid", nullable: true),
                granted_by = table.Column<Guid>(type: "uuid", nullable: false),
                valid_from = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                valid_until = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                revoked_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_scope_grants", x => x.id);
                table.CheckConstraint("ck_scope_grants_1", "NOT (unit_id IS NOT NULL AND center_id IS NOT NULL)");
                table.CheckConstraint("ck_scope_grants_2", "valid_until IS NULL OR valid_until > valid_from");
                table.ForeignKey(
                    name: "FK_scope_grants_accounts_account_id",
                    column: x => x.account_id,
                    principalSchema: "identity",
                    principalTable: "accounts",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_scope_grants_accounts_granted_by",
                    column: x => x.granted_by,
                    principalSchema: "identity",
                    principalTable: "accounts",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_scope_grants_centers_center_id",
                    column: x => x.center_id,
                    principalSchema: "organization",
                    principalTable: "centers",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_scope_grants_roles_role_id",
                    column: x => x.role_id,
                    principalSchema: "identity",
                    principalTable: "roles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_scope_grants_units_unit_id",
                    column: x => x.unit_id,
                    principalSchema: "organization",
                    principalTable: "units",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "sessions",
            schema: "identity",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                account_id = table.Column<Guid>(type: "uuid", nullable: false),
                session_digest = table.Column<byte[]>(type: "bytea", nullable: false),
                expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                revoked_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_sessions", x => x.id);
                table.CheckConstraint("ck_sessions_1", "length(session_digest) = 32");
                table.CheckConstraint("ck_sessions_2", "expires_at > created_at_utc");
                table.ForeignKey(
                    name: "FK_sessions_accounts_account_id",
                    column: x => x.account_id,
                    principalSchema: "identity",
                    principalTable: "accounts",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "application_decisions",
            schema: "people",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                application_id = table.Column<Guid>(type: "uuid", nullable: false),
                reviewer_id = table.Column<Guid>(type: "uuid", nullable: false),
                decision = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                note = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_application_decisions", x => x.id);
                table.CheckConstraint("ck_application_decisions_1", "decision IN ('approved','rejected','returned')");
                table.ForeignKey(
                    name: "FK_application_decisions_accounts_reviewer_id",
                    column: x => x.reviewer_id,
                    principalSchema: "identity",
                    principalTable: "accounts",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_application_decisions_instructor_applications_application_id",
                    column: x => x.application_id,
                    principalSchema: "people",
                    principalTable: "instructor_applications",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "conversion_events",
            schema: "people",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                application_id = table.Column<Guid>(type: "uuid", nullable: false),
                instructor_id = table.Column<Guid>(type: "uuid", nullable: false),
                actor_id = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_conversion_events", x => x.id);
                table.ForeignKey(
                    name: "FK_conversion_events_accounts_actor_id",
                    column: x => x.actor_id,
                    principalSchema: "identity",
                    principalTable: "accounts",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_conversion_events_instructor_applications_application_id",
                    column: x => x.application_id,
                    principalSchema: "people",
                    principalTable: "instructor_applications",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_conversion_events_instructor_profiles_instructor_id",
                    column: x => x.instructor_id,
                    principalSchema: "people",
                    principalTable: "instructor_profiles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "course_instructors",
            schema: "academic",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                course_id = table.Column<Guid>(type: "uuid", nullable: false),
                instructor_id = table.Column<Guid>(type: "uuid", nullable: false),
                role = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_course_instructors", x => x.id);
                table.UniqueConstraint("AK_course_instructors_course_id_instructor_id", x => new { x.course_id, x.instructor_id });
                table.ForeignKey(
                    name: "FK_course_instructors_courses_course_id",
                    column: x => x.course_id,
                    principalSchema: "academic",
                    principalTable: "courses",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_course_instructors_instructor_profiles_instructor_id",
                    column: x => x.instructor_id,
                    principalSchema: "people",
                    principalTable: "instructor_profiles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "instructor_availability_slots",
            schema: "academic",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                instructor_id = table.Column<Guid>(type: "uuid", nullable: false),
                center_id = table.Column<Guid>(type: "uuid", nullable: false),
                starts_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ends_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_instructor_availability_slots", x => x.id);
                table.CheckConstraint("ck_instructor_availability_slots_1", "ends_at > starts_at");
                table.ForeignKey(
                    name: "FK_instructor_availability_slots_centers_center_id",
                    column: x => x.center_id,
                    principalSchema: "organization",
                    principalTable: "centers",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_instructor_availability_slots_instructor_profiles_instructo~",
                    column: x => x.instructor_id,
                    principalSchema: "people",
                    principalTable: "instructor_profiles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "instructor_bank_refs",
            schema: "people",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                instructor_id = table.Column<Guid>(type: "uuid", nullable: false),
                iban_ciphertext = table.Column<byte[]>(type: "bytea", nullable: false),
                iban_digest = table.Column<byte[]>(type: "bytea", nullable: false),
                card_ciphertext = table.Column<byte[]>(type: "bytea", nullable: true),
                bank_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                is_active = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_instructor_bank_refs", x => x.id);
                table.CheckConstraint("ck_instructor_bank_refs_1", "length(iban_digest) = 32");
                table.ForeignKey(
                    name: "FK_instructor_bank_refs_instructor_profiles_instructor_id",
                    column: x => x.instructor_id,
                    principalSchema: "people",
                    principalTable: "instructor_profiles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "qualifications",
            schema: "people",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                instructor_id = table.Column<Guid>(type: "uuid", nullable: false),
                education_id = table.Column<Guid>(type: "uuid", nullable: true),
                title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                issuer = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                issued_on = table.Column<DateOnly>(type: "date", nullable: true),
                evidence_ref = table.Column<string>(type: "character varying(400)", maxLength: 400, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_qualifications", x => x.id);
                table.ForeignKey(
                    name: "FK_qualifications_education_defs_education_id",
                    column: x => x.education_id,
                    principalSchema: "catalog",
                    principalTable: "education_defs",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_qualifications_instructor_profiles_instructor_id",
                    column: x => x.instructor_id,
                    principalSchema: "people",
                    principalTable: "instructor_profiles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "enrollments",
            schema: "academic",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                course_id = table.Column<Guid>(type: "uuid", nullable: false),
                learner_id = table.Column<Guid>(type: "uuid", nullable: false),
                status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_enrollments", x => x.id);
                table.UniqueConstraint("AK_enrollments_course_id_learner_id", x => new { x.course_id, x.learner_id });
                table.CheckConstraint("ck_enrollments_1", "status IN ('pending','registered','withdrawn','completed')");
                table.ForeignKey(
                    name: "FK_enrollments_courses_course_id",
                    column: x => x.course_id,
                    principalSchema: "academic",
                    principalTable: "courses",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_enrollments_learner_profiles_learner_id",
                    column: x => x.learner_id,
                    principalSchema: "people",
                    principalTable: "learner_profiles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "learner_restrictions",
            schema: "people",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                learner_id = table.Column<Guid>(type: "uuid", nullable: false),
                category_id = table.Column<Guid>(type: "uuid", nullable: false),
                requested_by = table.Column<Guid>(type: "uuid", nullable: false),
                reason = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                valid_from = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                valid_until = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_learner_restrictions", x => x.id);
                table.CheckConstraint("ck_learner_restrictions_1", "status IN ('pending','active','rejected','revoked')");
                table.CheckConstraint("ck_learner_restrictions_2", "valid_until IS NULL OR valid_until > valid_from");
                table.ForeignKey(
                    name: "FK_learner_restrictions_accounts_requested_by",
                    column: x => x.requested_by,
                    principalSchema: "identity",
                    principalTable: "accounts",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_learner_restrictions_learner_profiles_learner_id",
                    column: x => x.learner_id,
                    principalSchema: "people",
                    principalTable: "learner_profiles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_learner_restrictions_restriction_categories_category_id",
                    column: x => x.category_id,
                    principalSchema: "people",
                    principalTable: "restriction_categories",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "student_profiles",
            schema: "people",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                learner_id = table.Column<Guid>(type: "uuid", nullable: false),
                student_code_ciphertext = table.Column<byte[]>(type: "bytea", nullable: true),
                university = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                major = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_student_profiles", x => x.id);
                table.ForeignKey(
                    name: "FK_student_profiles_learner_profiles_learner_id",
                    column: x => x.learner_id,
                    principalSchema: "people",
                    principalTable: "learner_profiles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "calendar_rule_days",
            schema: "academic",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                rule_id = table.Column<Guid>(type: "uuid", nullable: false),
                day_of_week = table.Column<int>(type: "integer", nullable: false),
                start_minute = table.Column<int>(type: "integer", nullable: false),
                duration_minutes = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_calendar_rule_days", x => x.id);
                table.CheckConstraint("ck_calendar_rule_days_1", "day_of_week BETWEEN 0 AND 6");
                table.CheckConstraint("ck_calendar_rule_days_2", "start_minute BETWEEN 0 AND 1439");
                table.CheckConstraint("ck_calendar_rule_days_3", "duration_minutes > 0");
                table.CheckConstraint("ck_calendar_rule_days_4", "start_minute + duration_minutes <= 1440");
                table.ForeignKey(
                    name: "FK_calendar_rule_days_calendar_rules_rule_id",
                    column: x => x.rule_id,
                    principalSchema: "academic",
                    principalTable: "calendar_rules",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "answer_options",
            schema: "evaluation",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                question_id = table.Column<Guid>(type: "uuid", nullable: false),
                position = table.Column<int>(type: "integer", nullable: false),
                label = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                score = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_answer_options", x => x.id);
                table.UniqueConstraint("AK_answer_options_id_question_id", x => new { x.id, x.question_id });
                table.CheckConstraint("ck_answer_options_1", "position > 0");
                table.CheckConstraint("ck_answer_options_2", "score >= 0");
                table.ForeignKey(
                    name: "FK_answer_options_questions_question_id",
                    column: x => x.question_id,
                    principalSchema: "evaluation",
                    principalTable: "questions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "allocations",
            schema: "inventory",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                center_id = table.Column<Guid>(type: "uuid", nullable: false),
                request_id = table.Column<Guid>(type: "uuid", nullable: true),
                allocated_by = table.Column<Guid>(type: "uuid", nullable: false),
                allocation_date = table.Column<DateOnly>(type: "date", nullable: false),
                operation_key = table.Column<Guid>(type: "uuid", nullable: false),
                status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_allocations", x => x.id);
                table.UniqueConstraint("AK_allocations_id_center_id", x => new { x.id, x.center_id });
                table.CheckConstraint("ck_allocations_1", "status IN ('pending','posted','cancelled')");
                table.ForeignKey(
                    name: "FK_allocations_accounts_allocated_by",
                    column: x => x.allocated_by,
                    principalSchema: "identity",
                    principalTable: "accounts",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_allocations_book_requests_request_id",
                    column: x => x.request_id,
                    principalSchema: "inventory",
                    principalTable: "book_requests",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_allocations_book_requests_request_id_center_id",
                    columns: x => new { x.request_id, x.center_id },
                    principalSchema: "inventory",
                    principalTable: "book_requests",
                    principalColumns: new[] { "id", "center_id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_allocations_centers_center_id",
                    column: x => x.center_id,
                    principalSchema: "organization",
                    principalTable: "centers",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "approval_decisions",
            schema: "inventory",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                request_id = table.Column<Guid>(type: "uuid", nullable: false),
                reviewer_id = table.Column<Guid>(type: "uuid", nullable: false),
                decision = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_approval_decisions", x => x.id);
                table.CheckConstraint("ck_approval_decisions_1", "decision IN ('approved','rejected','returned')");
                table.ForeignKey(
                    name: "FK_approval_decisions_accounts_reviewer_id",
                    column: x => x.reviewer_id,
                    principalSchema: "identity",
                    principalTable: "accounts",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_approval_decisions_book_requests_request_id",
                    column: x => x.request_id,
                    principalSchema: "inventory",
                    principalTable: "book_requests",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "request_lines",
            schema: "inventory",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                request_id = table.Column<Guid>(type: "uuid", nullable: false),
                book_id = table.Column<Guid>(type: "uuid", nullable: false),
                quantity = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_request_lines", x => x.id);
                table.CheckConstraint("ck_request_lines_1", "quantity > 0");
                table.ForeignKey(
                    name: "FK_request_lines_book_requests_request_id",
                    column: x => x.request_id,
                    principalSchema: "inventory",
                    principalTable: "book_requests",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_request_lines_books_list_book_id",
                    column: x => x.book_id,
                    principalSchema: "catalog",
                    principalTable: "books_list",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "discount_assignments",
            schema: "finance",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                version_id = table.Column<Guid>(type: "uuid", nullable: false),
                learner_id = table.Column<Guid>(type: "uuid", nullable: false),
                import_batch_id = table.Column<Guid>(type: "uuid", nullable: true),
                assigned_by = table.Column<Guid>(type: "uuid", nullable: false),
                revoked_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_discount_assignments", x => x.id);
                table.ForeignKey(
                    name: "FK_discount_assignments_accounts_assigned_by",
                    column: x => x.assigned_by,
                    principalSchema: "identity",
                    principalTable: "accounts",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_discount_assignments_discount_import_batches_import_batch_id",
                    column: x => x.import_batch_id,
                    principalSchema: "finance",
                    principalTable: "discount_import_batches",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_discount_assignments_discount_import_batches_import_batch_i~",
                    columns: x => new { x.import_batch_id, x.version_id },
                    principalSchema: "finance",
                    principalTable: "discount_import_batches",
                    principalColumns: new[] { "id", "version_id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_discount_assignments_discount_policy_versions_version_id",
                    column: x => x.version_id,
                    principalSchema: "finance",
                    principalTable: "discount_policy_versions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_discount_assignments_learner_profiles_learner_id",
                    column: x => x.learner_id,
                    principalSchema: "people",
                    principalTable: "learner_profiles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "amendments",
            schema: "inventory",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                sale_id = table.Column<Guid>(type: "uuid", nullable: false),
                requested_by = table.Column<Guid>(type: "uuid", nullable: false),
                approved_by = table.Column<Guid>(type: "uuid", nullable: true),
                reason = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                operation_key = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_amendments", x => x.id);
                table.ForeignKey(
                    name: "FK_amendments_accounts_approved_by",
                    column: x => x.approved_by,
                    principalSchema: "identity",
                    principalTable: "accounts",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_amendments_accounts_requested_by",
                    column: x => x.requested_by,
                    principalSchema: "identity",
                    principalTable: "accounts",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_amendments_sales_sale_id",
                    column: x => x.sale_id,
                    principalSchema: "inventory",
                    principalTable: "sales",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "payment_intents",
            schema: "finance",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                sale_id = table.Column<Guid>(type: "uuid", nullable: false),
                provider = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                method = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                amount = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                operation_key = table.Column<Guid>(type: "uuid", nullable: false),
                status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_payment_intents", x => x.id);
                table.CheckConstraint("ck_payment_intents_1", "amount > 0");
                table.CheckConstraint("ck_payment_intents_2", "status IN ('pending','confirmed','failed','cancelled')");
                table.ForeignKey(
                    name: "FK_payment_intents_sales_sale_id",
                    column: x => x.sale_id,
                    principalSchema: "inventory",
                    principalTable: "sales",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_payment_intents_sales_sale_id_currency",
                    columns: x => new { x.sale_id, x.currency },
                    principalSchema: "inventory",
                    principalTable: "sales",
                    principalColumns: new[] { "id", "currency" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "sale_lines",
            schema: "inventory",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                sale_id = table.Column<Guid>(type: "uuid", nullable: false),
                center_id = table.Column<Guid>(type: "uuid", nullable: false),
                book_id = table.Column<Guid>(type: "uuid", nullable: false),
                stock_id = table.Column<Guid>(type: "uuid", nullable: false),
                quantity = table.Column<int>(type: "integer", nullable: false),
                unit_price = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                discount_amount = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_sale_lines", x => x.id);
                table.UniqueConstraint("AK_sale_lines_id_stock_id", x => new { x.id, x.stock_id });
                table.CheckConstraint("ck_sale_lines_1", "quantity > 0");
                table.CheckConstraint("ck_sale_lines_2", "unit_price >= 0");
                table.CheckConstraint("ck_sale_lines_3", "discount_amount >= 0");
                table.CheckConstraint("ck_sale_lines_4", "discount_amount <= unit_price * quantity");
                table.ForeignKey(
                    name: "FK_sale_lines_books_list_book_id",
                    column: x => x.book_id,
                    principalSchema: "catalog",
                    principalTable: "books_list",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_sale_lines_center_stock_stock_id_center_id_book_id",
                    columns: x => new { x.stock_id, x.center_id, x.book_id },
                    principalSchema: "inventory",
                    principalTable: "center_stock",
                    principalColumns: new[] { "id", "center_id", "book_id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_sale_lines_centers_center_id",
                    column: x => x.center_id,
                    principalSchema: "organization",
                    principalTable: "centers",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_sale_lines_sales_sale_id",
                    column: x => x.sale_id,
                    principalSchema: "inventory",
                    principalTable: "sales",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_sale_lines_sales_sale_id_center_id",
                    columns: x => new { x.sale_id, x.center_id },
                    principalSchema: "inventory",
                    principalTable: "sales",
                    principalColumns: new[] { "id", "center_id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "class_sessions",
            schema: "academic",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                course_id = table.Column<Guid>(type: "uuid", nullable: false),
                classroom_id = table.Column<Guid>(type: "uuid", nullable: true),
                instructor_id = table.Column<Guid>(type: "uuid", nullable: false),
                starts_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ends_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_class_sessions", x => x.id);
                table.CheckConstraint("ck_class_sessions_1", "ends_at > starts_at");
                table.CheckConstraint("ck_class_sessions_2", "status IN ('scheduled','held','cancelled')");
                table.ForeignKey(
                    name: "FK_class_sessions_classrooms_classroom_id",
                    column: x => x.classroom_id,
                    principalSchema: "organization",
                    principalTable: "classrooms",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_class_sessions_course_instructors_course_id_instructor_id",
                    columns: x => new { x.course_id, x.instructor_id },
                    principalSchema: "academic",
                    principalTable: "course_instructors",
                    principalColumns: new[] { "course_id", "instructor_id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_class_sessions_courses_course_id",
                    column: x => x.course_id,
                    principalSchema: "academic",
                    principalTable: "courses",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_class_sessions_instructor_profiles_instructor_id",
                    column: x => x.instructor_id,
                    principalSchema: "people",
                    principalTable: "instructor_profiles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "instructor_evaluation_assignments",
            schema: "evaluation",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                form_version_id = table.Column<Guid>(type: "uuid", nullable: false),
                course_id = table.Column<Guid>(type: "uuid", nullable: false),
                instructor_id = table.Column<Guid>(type: "uuid", nullable: false),
                assigned_by = table.Column<Guid>(type: "uuid", nullable: false),
                opens_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                closes_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_instructor_evaluation_assignments", x => x.id);
                table.UniqueConstraint("AK_instructor_evaluation_assignments_id_form_version_id", x => new { x.id, x.form_version_id });
                table.CheckConstraint("ck_instructor_evaluation_assignments_1", "closes_at > opens_at");
                table.ForeignKey(
                    name: "FK_instructor_evaluation_assignments_accounts_assigned_by",
                    column: x => x.assigned_by,
                    principalSchema: "identity",
                    principalTable: "accounts",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_instructor_evaluation_assignments_course_instructors_course~",
                    columns: x => new { x.course_id, x.instructor_id },
                    principalSchema: "academic",
                    principalTable: "course_instructors",
                    principalColumns: new[] { "course_id", "instructor_id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_instructor_evaluation_assignments_courses_course_id",
                    column: x => x.course_id,
                    principalSchema: "academic",
                    principalTable: "courses",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_instructor_evaluation_assignments_form_versions_form_versio~",
                    column: x => x.form_version_id,
                    principalSchema: "evaluation",
                    principalTable: "form_versions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_instructor_evaluation_assignments_instructor_profiles_instr~",
                    column: x => x.instructor_id,
                    principalSchema: "people",
                    principalTable: "instructor_profiles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "survey_responses",
            schema: "evaluation",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                assignment_id = table.Column<Guid>(type: "uuid", nullable: false),
                form_version_id = table.Column<Guid>(type: "uuid", nullable: false),
                course_id = table.Column<Guid>(type: "uuid", nullable: false),
                learner_id = table.Column<Guid>(type: "uuid", nullable: false),
                submitted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_survey_responses", x => x.id);
                table.UniqueConstraint("AK_survey_responses_id_form_version_id", x => new { x.id, x.form_version_id });
                table.ForeignKey(
                    name: "FK_survey_responses_course_survey_assignments_assignment_id",
                    column: x => x.assignment_id,
                    principalSchema: "evaluation",
                    principalTable: "course_survey_assignments",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_survey_responses_course_survey_assignments_assignment_id_co~",
                    columns: x => new { x.assignment_id, x.course_id },
                    principalSchema: "evaluation",
                    principalTable: "course_survey_assignments",
                    principalColumns: new[] { "id", "course_id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_survey_responses_course_survey_assignments_assignment_id_fo~",
                    columns: x => new { x.assignment_id, x.form_version_id },
                    principalSchema: "evaluation",
                    principalTable: "course_survey_assignments",
                    principalColumns: new[] { "id", "form_version_id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_survey_responses_courses_course_id",
                    column: x => x.course_id,
                    principalSchema: "academic",
                    principalTable: "courses",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_survey_responses_enrollments_course_id_learner_id",
                    columns: x => new { x.course_id, x.learner_id },
                    principalSchema: "academic",
                    principalTable: "enrollments",
                    principalColumns: new[] { "course_id", "learner_id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_survey_responses_form_versions_form_version_id",
                    column: x => x.form_version_id,
                    principalSchema: "evaluation",
                    principalTable: "form_versions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_survey_responses_learner_profiles_learner_id",
                    column: x => x.learner_id,
                    principalSchema: "people",
                    principalTable: "learner_profiles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "restriction_decisions",
            schema: "people",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                restriction_id = table.Column<Guid>(type: "uuid", nullable: false),
                reviewer_id = table.Column<Guid>(type: "uuid", nullable: false),
                decision = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                reason = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_restriction_decisions", x => x.id);
                table.CheckConstraint("ck_restriction_decisions_1", "decision IN ('approved','rejected','revoked')");
                table.ForeignKey(
                    name: "FK_restriction_decisions_accounts_reviewer_id",
                    column: x => x.reviewer_id,
                    principalSchema: "identity",
                    principalTable: "accounts",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_restriction_decisions_learner_restrictions_restriction_id",
                    column: x => x.restriction_id,
                    principalSchema: "people",
                    principalTable: "learner_restrictions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "allocation_lines",
            schema: "inventory",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                allocation_id = table.Column<Guid>(type: "uuid", nullable: false),
                center_id = table.Column<Guid>(type: "uuid", nullable: false),
                book_id = table.Column<Guid>(type: "uuid", nullable: false),
                stock_id = table.Column<Guid>(type: "uuid", nullable: false),
                quantity = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_allocation_lines", x => x.id);
                table.UniqueConstraint("AK_allocation_lines_id_stock_id", x => new { x.id, x.stock_id });
                table.CheckConstraint("ck_allocation_lines_1", "quantity > 0");
                table.ForeignKey(
                    name: "FK_allocation_lines_allocations_allocation_id",
                    column: x => x.allocation_id,
                    principalSchema: "inventory",
                    principalTable: "allocations",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_allocation_lines_allocations_allocation_id_center_id",
                    columns: x => new { x.allocation_id, x.center_id },
                    principalSchema: "inventory",
                    principalTable: "allocations",
                    principalColumns: new[] { "id", "center_id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_allocation_lines_books_list_book_id",
                    column: x => x.book_id,
                    principalSchema: "catalog",
                    principalTable: "books_list",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_allocation_lines_center_stock_stock_id_center_id_book_id",
                    columns: x => new { x.stock_id, x.center_id, x.book_id },
                    principalSchema: "inventory",
                    principalTable: "center_stock",
                    principalColumns: new[] { "id", "center_id", "book_id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_allocation_lines_centers_center_id",
                    column: x => x.center_id,
                    principalSchema: "organization",
                    principalTable: "centers",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "redemption_events",
            schema: "finance",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                assignment_id = table.Column<Guid>(type: "uuid", nullable: false),
                sale_id = table.Column<Guid>(type: "uuid", nullable: false),
                amount = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                operation_key = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_redemption_events", x => x.id);
                table.CheckConstraint("ck_redemption_events_1", "amount >= 0");
                table.ForeignKey(
                    name: "FK_redemption_events_discount_assignments_assignment_id",
                    column: x => x.assignment_id,
                    principalSchema: "finance",
                    principalTable: "discount_assignments",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_redemption_events_sales_sale_id",
                    column: x => x.sale_id,
                    principalSchema: "inventory",
                    principalTable: "sales",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "payment_events",
            schema: "finance",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                intent_id = table.Column<Guid>(type: "uuid", nullable: false),
                provider = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                external_event_id = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                event_type = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                amount = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: true),
                verified_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_payment_events", x => x.id);
                table.CheckConstraint("ck_payment_events_1", "amount IS NULL OR amount >= 0");
                table.ForeignKey(
                    name: "FK_payment_events_payment_intents_intent_id",
                    column: x => x.intent_id,
                    principalSchema: "finance",
                    principalTable: "payment_intents",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "reservations",
            schema: "inventory",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                sale_line_id = table.Column<Guid>(type: "uuid", nullable: false),
                stock_id = table.Column<Guid>(type: "uuid", nullable: false),
                quantity = table.Column<int>(type: "integer", nullable: false),
                expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_reservations", x => x.id);
                table.CheckConstraint("ck_reservations_1", "quantity > 0");
                table.CheckConstraint("ck_reservations_2", "expires_at > created_at_utc");
                table.CheckConstraint("ck_reservations_3", "status IN ('reserved','released','consumed','expired')");
                table.ForeignKey(
                    name: "FK_reservations_sale_lines_sale_line_id",
                    column: x => x.sale_line_id,
                    principalSchema: "inventory",
                    principalTable: "sale_lines",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_reservations_sale_lines_sale_line_id_stock_id",
                    columns: x => new { x.sale_line_id, x.stock_id },
                    principalSchema: "inventory",
                    principalTable: "sale_lines",
                    principalColumns: new[] { "id", "stock_id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "session_conflicts",
            schema: "academic",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                session_id = table.Column<Guid>(type: "uuid", nullable: false),
                conflicting_session_id = table.Column<Guid>(type: "uuid", nullable: false),
                conflict_type = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                resolved_by = table.Column<Guid>(type: "uuid", nullable: true),
                reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_session_conflicts", x => x.id);
                table.CheckConstraint("ck_session_conflicts_1", "session_id <> conflicting_session_id");
                table.ForeignKey(
                    name: "FK_session_conflicts_accounts_resolved_by",
                    column: x => x.resolved_by,
                    principalSchema: "identity",
                    principalTable: "accounts",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_session_conflicts_class_sessions_conflicting_session_id",
                    column: x => x.conflicting_session_id,
                    principalSchema: "academic",
                    principalTable: "class_sessions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_session_conflicts_class_sessions_session_id",
                    column: x => x.session_id,
                    principalSchema: "academic",
                    principalTable: "class_sessions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "instructor_evaluation_responses",
            schema: "evaluation",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                assignment_id = table.Column<Guid>(type: "uuid", nullable: false),
                form_version_id = table.Column<Guid>(type: "uuid", nullable: false),
                evaluator_id = table.Column<Guid>(type: "uuid", nullable: false),
                submitted_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                total_score = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_instructor_evaluation_responses", x => x.id);
                table.UniqueConstraint("AK_instructor_evaluation_responses_id_form_version_id", x => new { x.id, x.form_version_id });
                table.CheckConstraint("ck_instructor_evaluation_responses_1", "total_score IS NULL OR total_score >= 0");
                table.ForeignKey(
                    name: "FK_instructor_evaluation_responses_accounts_evaluator_id",
                    column: x => x.evaluator_id,
                    principalSchema: "identity",
                    principalTable: "accounts",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_instructor_evaluation_responses_form_versions_form_version_~",
                    column: x => x.form_version_id,
                    principalSchema: "evaluation",
                    principalTable: "form_versions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_instructor_evaluation_responses_instructor_evaluation_assig~",
                    column: x => x.assignment_id,
                    principalSchema: "evaluation",
                    principalTable: "instructor_evaluation_assignments",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_instructor_evaluation_responses_instructor_evaluation_assi~1",
                    columns: x => new { x.assignment_id, x.form_version_id },
                    principalSchema: "evaluation",
                    principalTable: "instructor_evaluation_assignments",
                    principalColumns: new[] { "id", "form_version_id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "survey_answers",
            schema: "evaluation",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                response_id = table.Column<Guid>(type: "uuid", nullable: false),
                form_version_id = table.Column<Guid>(type: "uuid", nullable: false),
                question_id = table.Column<Guid>(type: "uuid", nullable: false),
                option_id = table.Column<Guid>(type: "uuid", nullable: true),
                text_answer = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                numeric_answer = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_survey_answers", x => x.id);
                table.CheckConstraint("ck_survey_answers_1", "num_nonnulls(option_id,text_answer,numeric_answer) = 1");
                table.ForeignKey(
                    name: "FK_survey_answers_answer_options_option_id_question_id",
                    columns: x => new { x.option_id, x.question_id },
                    principalSchema: "evaluation",
                    principalTable: "answer_options",
                    principalColumns: new[] { "id", "question_id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_survey_answers_form_versions_form_version_id",
                    column: x => x.form_version_id,
                    principalSchema: "evaluation",
                    principalTable: "form_versions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_survey_answers_questions_question_id",
                    column: x => x.question_id,
                    principalSchema: "evaluation",
                    principalTable: "questions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_survey_answers_questions_question_id_form_version_id",
                    columns: x => new { x.question_id, x.form_version_id },
                    principalSchema: "evaluation",
                    principalTable: "questions",
                    principalColumns: new[] { "id", "form_version_id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_survey_answers_survey_responses_response_id",
                    column: x => x.response_id,
                    principalSchema: "evaluation",
                    principalTable: "survey_responses",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_survey_answers_survey_responses_response_id_form_version_id",
                    columns: x => new { x.response_id, x.form_version_id },
                    principalSchema: "evaluation",
                    principalTable: "survey_responses",
                    principalColumns: new[] { "id", "form_version_id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "stock_movements",
            schema: "inventory",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                stock_id = table.Column<Guid>(type: "uuid", nullable: false),
                quantity_delta = table.Column<int>(type: "integer", nullable: false),
                movement_type = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                operation_key = table.Column<Guid>(type: "uuid", nullable: false),
                actor_id = table.Column<Guid>(type: "uuid", nullable: false),
                allocation_line_id = table.Column<Guid>(type: "uuid", nullable: true),
                sale_line_id = table.Column<Guid>(type: "uuid", nullable: true),
                amendment_id = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_stock_movements", x => x.id);
                table.CheckConstraint("ck_stock_movements_1", "quantity_delta <> 0");
                table.CheckConstraint("ck_stock_movements_2", "num_nonnulls(allocation_line_id,sale_line_id,amendment_id) <= 1");
                table.ForeignKey(
                    name: "FK_stock_movements_accounts_actor_id",
                    column: x => x.actor_id,
                    principalSchema: "identity",
                    principalTable: "accounts",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_stock_movements_allocation_lines_allocation_line_id",
                    column: x => x.allocation_line_id,
                    principalSchema: "inventory",
                    principalTable: "allocation_lines",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_stock_movements_allocation_lines_allocation_line_id_stock_id",
                    columns: x => new { x.allocation_line_id, x.stock_id },
                    principalSchema: "inventory",
                    principalTable: "allocation_lines",
                    principalColumns: new[] { "id", "stock_id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_stock_movements_amendments_amendment_id",
                    column: x => x.amendment_id,
                    principalSchema: "inventory",
                    principalTable: "amendments",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_stock_movements_center_stock_stock_id",
                    column: x => x.stock_id,
                    principalSchema: "inventory",
                    principalTable: "center_stock",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_stock_movements_sale_lines_sale_line_id",
                    column: x => x.sale_line_id,
                    principalSchema: "inventory",
                    principalTable: "sale_lines",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_stock_movements_sale_lines_sale_line_id_stock_id",
                    columns: x => new { x.sale_line_id, x.stock_id },
                    principalSchema: "inventory",
                    principalTable: "sale_lines",
                    principalColumns: new[] { "id", "stock_id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "instructor_evaluation_answers",
            schema: "evaluation",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                response_id = table.Column<Guid>(type: "uuid", nullable: false),
                form_version_id = table.Column<Guid>(type: "uuid", nullable: false),
                question_id = table.Column<Guid>(type: "uuid", nullable: false),
                option_id = table.Column<Guid>(type: "uuid", nullable: true),
                text_answer = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                numeric_answer = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_instructor_evaluation_answers", x => x.id);
                table.CheckConstraint("ck_instructor_evaluation_answers_1", "num_nonnulls(option_id,text_answer,numeric_answer) = 1");
                table.ForeignKey(
                    name: "FK_instructor_evaluation_answers_answer_options_option_id_ques~",
                    columns: x => new { x.option_id, x.question_id },
                    principalSchema: "evaluation",
                    principalTable: "answer_options",
                    principalColumns: new[] { "id", "question_id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_instructor_evaluation_answers_form_versions_form_version_id",
                    column: x => x.form_version_id,
                    principalSchema: "evaluation",
                    principalTable: "form_versions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_instructor_evaluation_answers_instructor_evaluation_respons~",
                    column: x => x.response_id,
                    principalSchema: "evaluation",
                    principalTable: "instructor_evaluation_responses",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_instructor_evaluation_answers_instructor_evaluation_respon~1",
                    columns: x => new { x.response_id, x.form_version_id },
                    principalSchema: "evaluation",
                    principalTable: "instructor_evaluation_responses",
                    principalColumns: new[] { "id", "form_version_id" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_instructor_evaluation_answers_questions_question_id",
                    column: x => x.question_id,
                    principalSchema: "evaluation",
                    principalTable: "questions",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_instructor_evaluation_answers_questions_question_id_form_ve~",
                    columns: x => new { x.question_id, x.form_version_id },
                    principalSchema: "evaluation",
                    principalTable: "questions",
                    principalColumns: new[] { "id", "form_version_id" },
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_account_security_events_account_id_created_at_utc",
            schema: "identity",
            table: "account_security_events",
            columns: new[] { "account_id", "created_at_utc" });

        migrationBuilder.CreateIndex(
            name: "IX_account_states_account_id_created_at_utc",
            schema: "identity",
            table: "account_states",
            columns: new[] { "account_id", "created_at_utc" });

        migrationBuilder.CreateIndex(
            name: "IX_account_states_actor_id",
            schema: "identity",
            table: "account_states",
            column: "actor_id");

        migrationBuilder.CreateIndex(
            name: "IX_accounts_issuer_subject",
            schema: "identity",
            table: "accounts",
            columns: new[] { "issuer", "subject" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_accounts_person_id",
            schema: "identity",
            table: "accounts",
            column: "person_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_activation_challenges_account_id",
            schema: "identity",
            table: "activation_challenges",
            column: "account_id");

        migrationBuilder.CreateIndex(
            name: "IX_activation_challenges_token_digest",
            schema: "identity",
            table: "activation_challenges",
            column: "token_digest",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_allocation_lines_allocation_id_book_id",
            schema: "inventory",
            table: "allocation_lines",
            columns: new[] { "allocation_id", "book_id" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_allocation_lines_allocation_id_center_id",
            schema: "inventory",
            table: "allocation_lines",
            columns: new[] { "allocation_id", "center_id" });

        migrationBuilder.CreateIndex(
            name: "IX_allocation_lines_book_id",
            schema: "inventory",
            table: "allocation_lines",
            column: "book_id");

        migrationBuilder.CreateIndex(
            name: "IX_allocation_lines_center_id",
            schema: "inventory",
            table: "allocation_lines",
            column: "center_id");

        migrationBuilder.CreateIndex(
            name: "IX_allocation_lines_stock_id_center_id_book_id",
            schema: "inventory",
            table: "allocation_lines",
            columns: new[] { "stock_id", "center_id", "book_id" });

        migrationBuilder.CreateIndex(
            name: "IX_allocations_allocated_by",
            schema: "inventory",
            table: "allocations",
            column: "allocated_by");

        migrationBuilder.CreateIndex(
            name: "IX_allocations_center_id",
            schema: "inventory",
            table: "allocations",
            column: "center_id");

        migrationBuilder.CreateIndex(
            name: "IX_allocations_operation_key",
            schema: "inventory",
            table: "allocations",
            column: "operation_key",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_allocations_request_id_center_id",
            schema: "inventory",
            table: "allocations",
            columns: new[] { "request_id", "center_id" });

        migrationBuilder.CreateIndex(
            name: "IX_amendments_approved_by",
            schema: "inventory",
            table: "amendments",
            column: "approved_by");

        migrationBuilder.CreateIndex(
            name: "IX_amendments_operation_key",
            schema: "inventory",
            table: "amendments",
            column: "operation_key",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_amendments_requested_by",
            schema: "inventory",
            table: "amendments",
            column: "requested_by");

        migrationBuilder.CreateIndex(
            name: "IX_amendments_sale_id",
            schema: "inventory",
            table: "amendments",
            column: "sale_id");

        migrationBuilder.CreateIndex(
            name: "IX_annual_compensation_rules_year_currency",
            schema: "finance",
            table: "annual_compensation_rules",
            columns: new[] { "year", "currency" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_answer_options_question_id_position",
            schema: "evaluation",
            table: "answer_options",
            columns: new[] { "question_id", "position" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_application_decisions_application_id",
            schema: "people",
            table: "application_decisions",
            column: "application_id");

        migrationBuilder.CreateIndex(
            name: "IX_application_decisions_reviewer_id",
            schema: "people",
            table: "application_decisions",
            column: "reviewer_id");

        migrationBuilder.CreateIndex(
            name: "IX_approval_decisions_request_id",
            schema: "inventory",
            table: "approval_decisions",
            column: "request_id");

        migrationBuilder.CreateIndex(
            name: "IX_approval_decisions_reviewer_id",
            schema: "inventory",
            table: "approval_decisions",
            column: "reviewer_id");

        migrationBuilder.CreateIndex(
            name: "IX_bank_accounts_center_id_iban_digest",
            schema: "finance",
            table: "bank_accounts",
            columns: new[] { "center_id", "iban_digest" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_book_requests_center_id_status",
            schema: "inventory",
            table: "book_requests",
            columns: new[] { "center_id", "status" });

        migrationBuilder.CreateIndex(
            name: "IX_book_requests_requested_by",
            schema: "inventory",
            table: "book_requests",
            column: "requested_by");

        migrationBuilder.CreateIndex(
            name: "IX_calendar_rule_days_rule_id_day_of_week_start_minute",
            schema: "academic",
            table: "calendar_rule_days",
            columns: new[] { "rule_id", "day_of_week", "start_minute" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_calendar_rules_course_id",
            schema: "academic",
            table: "calendar_rules",
            column: "course_id");

        migrationBuilder.CreateIndex(
            name: "IX_center_stock_book_id",
            schema: "inventory",
            table: "center_stock",
            column: "book_id");

        migrationBuilder.CreateIndex(
            name: "IX_center_stock_center_id_book_id",
            schema: "inventory",
            table: "center_stock",
            columns: new[] { "center_id", "book_id" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_center_targets_center_id_year_name",
            schema: "planning",
            table: "center_targets",
            columns: new[] { "center_id", "year", "name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_class_sessions_classroom_id_starts_at",
            schema: "academic",
            table: "class_sessions",
            columns: new[] { "classroom_id", "starts_at" });

        migrationBuilder.CreateIndex(
            name: "IX_class_sessions_course_id_instructor_id",
            schema: "academic",
            table: "class_sessions",
            columns: new[] { "course_id", "instructor_id" });

        migrationBuilder.CreateIndex(
            name: "IX_class_sessions_course_id_starts_at",
            schema: "academic",
            table: "class_sessions",
            columns: new[] { "course_id", "starts_at" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_class_sessions_instructor_id_starts_at",
            schema: "academic",
            table: "class_sessions",
            columns: new[] { "instructor_id", "starts_at" });

        migrationBuilder.CreateIndex(
            name: "IX_classroom_availability_slots_classroom_id_starts_at",
            schema: "academic",
            table: "classroom_availability_slots",
            columns: new[] { "classroom_id", "starts_at" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_conversion_events_actor_id",
            schema: "people",
            table: "conversion_events",
            column: "actor_id");

        migrationBuilder.CreateIndex(
            name: "IX_conversion_events_application_id",
            schema: "people",
            table: "conversion_events",
            column: "application_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_conversion_events_instructor_id",
            schema: "people",
            table: "conversion_events",
            column: "instructor_id");

        migrationBuilder.CreateIndex(
            name: "IX_course_definitions_code",
            schema: "academic",
            table: "course_definitions",
            column: "code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_course_definitions_edu_group_id",
            schema: "academic",
            table: "course_definitions",
            column: "edu_group_id");

        migrationBuilder.CreateIndex(
            name: "IX_course_definitions_grading_pattern_id",
            schema: "academic",
            table: "course_definitions",
            column: "grading_pattern_id");

        migrationBuilder.CreateIndex(
            name: "IX_course_instructors_instructor_id",
            schema: "academic",
            table: "course_instructors",
            column: "instructor_id");

        migrationBuilder.CreateIndex(
            name: "IX_course_survey_assignments_assigned_by",
            schema: "evaluation",
            table: "course_survey_assignments",
            column: "assigned_by");

        migrationBuilder.CreateIndex(
            name: "IX_course_survey_assignments_course_id",
            schema: "evaluation",
            table: "course_survey_assignments",
            column: "course_id");

        migrationBuilder.CreateIndex(
            name: "IX_course_survey_assignments_form_version_id_course_id",
            schema: "evaluation",
            table: "course_survey_assignments",
            columns: new[] { "form_version_id", "course_id" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_courses_definition_id",
            schema: "academic",
            table: "courses",
            column: "definition_id");

        migrationBuilder.CreateIndex(
            name: "IX_courses_term_id_code",
            schema: "academic",
            table: "courses",
            columns: new[] { "term_id", "code" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_discount_assignments_assigned_by",
            schema: "finance",
            table: "discount_assignments",
            column: "assigned_by");

        migrationBuilder.CreateIndex(
            name: "IX_discount_assignments_import_batch_id_version_id",
            schema: "finance",
            table: "discount_assignments",
            columns: new[] { "import_batch_id", "version_id" });

        migrationBuilder.CreateIndex(
            name: "IX_discount_assignments_learner_id",
            schema: "finance",
            table: "discount_assignments",
            column: "learner_id");

        migrationBuilder.CreateIndex(
            name: "IX_discount_assignments_version_id_learner_id",
            schema: "finance",
            table: "discount_assignments",
            columns: new[] { "version_id", "learner_id" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_discount_import_batches_requested_by",
            schema: "finance",
            table: "discount_import_batches",
            column: "requested_by");

        migrationBuilder.CreateIndex(
            name: "IX_discount_import_batches_version_id_source_digest",
            schema: "finance",
            table: "discount_import_batches",
            columns: new[] { "version_id", "source_digest" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_discount_limits_version_id",
            schema: "finance",
            table: "discount_limits",
            column: "version_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_discount_policies_code",
            schema: "finance",
            table: "discount_policies",
            column: "code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_discount_policy_versions_policy_id_version_number",
            schema: "finance",
            table: "discount_policy_versions",
            columns: new[] { "policy_id", "version_number" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_enrollments_learner_id",
            schema: "academic",
            table: "enrollments",
            column: "learner_id");

        migrationBuilder.CreateIndex(
            name: "IX_examiner_assignments_center_id",
            schema: "people",
            table: "examiner_assignments",
            column: "center_id");

        migrationBuilder.CreateIndex(
            name: "IX_examiner_assignments_person_id_center_id_specialty_valid_fr~",
            schema: "people",
            table: "examiner_assignments",
            columns: new[] { "person_id", "center_id", "specialty", "valid_from" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_external_sync_jobs_operation_key",
            schema: "integration",
            table: "external_sync_jobs",
            column: "operation_key",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_external_sync_jobs_status_next_attempt_at",
            schema: "integration",
            table: "external_sync_jobs",
            columns: new[] { "status", "next_attempt_at" });

        migrationBuilder.CreateIndex(
            name: "IX_form_versions_form_id_version_number",
            schema: "evaluation",
            table: "form_versions",
            columns: new[] { "form_id", "version_number" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_forms_code",
            schema: "evaluation",
            table: "forms",
            column: "code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_gateway_configs_bank_account_id",
            schema: "finance",
            table: "gateway_configs",
            column: "bank_account_id");

        migrationBuilder.CreateIndex(
            name: "IX_gateway_configs_provider_merchant_code",
            schema: "finance",
            table: "gateway_configs",
            columns: new[] { "provider", "merchant_code" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_gateway_configs_secret_ref_id",
            schema: "finance",
            table: "gateway_configs",
            column: "secret_ref_id");

        migrationBuilder.CreateIndex(
            name: "IX_idempotency_records_scope_request_key",
            schema: "integration",
            table: "idempotency_records",
            columns: new[] { "scope", "request_key" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_inbox_messages_consumer_message_id",
            schema: "integration",
            table: "inbox_messages",
            columns: new[] { "consumer", "message_id" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_instructor_applications_center_id_status",
            schema: "people",
            table: "instructor_applications",
            columns: new[] { "center_id", "status" });

        migrationBuilder.CreateIndex(
            name: "IX_instructor_applications_person_id",
            schema: "people",
            table: "instructor_applications",
            column: "person_id");

        migrationBuilder.CreateIndex(
            name: "IX_instructor_availability_slots_center_id",
            schema: "academic",
            table: "instructor_availability_slots",
            column: "center_id");

        migrationBuilder.CreateIndex(
            name: "IX_instructor_availability_slots_instructor_id_center_id_start~",
            schema: "academic",
            table: "instructor_availability_slots",
            columns: new[] { "instructor_id", "center_id", "starts_at" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_instructor_availability_slots_instructor_id_ends_at",
            schema: "academic",
            table: "instructor_availability_slots",
            columns: new[] { "instructor_id", "ends_at" });

        migrationBuilder.CreateIndex(
            name: "IX_instructor_bank_refs_instructor_id_iban_digest",
            schema: "people",
            table: "instructor_bank_refs",
            columns: new[] { "instructor_id", "iban_digest" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_instructor_evaluation_answers_form_version_id",
            schema: "evaluation",
            table: "instructor_evaluation_answers",
            column: "form_version_id");

        migrationBuilder.CreateIndex(
            name: "IX_instructor_evaluation_answers_option_id_question_id",
            schema: "evaluation",
            table: "instructor_evaluation_answers",
            columns: new[] { "option_id", "question_id" });

        migrationBuilder.CreateIndex(
            name: "IX_instructor_evaluation_answers_question_id_form_version_id",
            schema: "evaluation",
            table: "instructor_evaluation_answers",
            columns: new[] { "question_id", "form_version_id" });

        migrationBuilder.CreateIndex(
            name: "IX_instructor_evaluation_answers_response_id_form_version_id",
            schema: "evaluation",
            table: "instructor_evaluation_answers",
            columns: new[] { "response_id", "form_version_id" });

        migrationBuilder.CreateIndex(
            name: "IX_instructor_evaluation_answers_response_id_question_id",
            schema: "evaluation",
            table: "instructor_evaluation_answers",
            columns: new[] { "response_id", "question_id" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_instructor_evaluation_assignments_assigned_by",
            schema: "evaluation",
            table: "instructor_evaluation_assignments",
            column: "assigned_by");

        migrationBuilder.CreateIndex(
            name: "IX_instructor_evaluation_assignments_course_id_instructor_id",
            schema: "evaluation",
            table: "instructor_evaluation_assignments",
            columns: new[] { "course_id", "instructor_id" });

        migrationBuilder.CreateIndex(
            name: "IX_instructor_evaluation_assignments_form_version_id_course_id~",
            schema: "evaluation",
            table: "instructor_evaluation_assignments",
            columns: new[] { "form_version_id", "course_id", "instructor_id" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_instructor_evaluation_assignments_instructor_id",
            schema: "evaluation",
            table: "instructor_evaluation_assignments",
            column: "instructor_id");

        migrationBuilder.CreateIndex(
            name: "IX_instructor_evaluation_responses_assignment_id_evaluator_id",
            schema: "evaluation",
            table: "instructor_evaluation_responses",
            columns: new[] { "assignment_id", "evaluator_id" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_instructor_evaluation_responses_assignment_id_form_version_~",
            schema: "evaluation",
            table: "instructor_evaluation_responses",
            columns: new[] { "assignment_id", "form_version_id" });

        migrationBuilder.CreateIndex(
            name: "IX_instructor_evaluation_responses_evaluator_id",
            schema: "evaluation",
            table: "instructor_evaluation_responses",
            column: "evaluator_id");

        migrationBuilder.CreateIndex(
            name: "IX_instructor_evaluation_responses_form_version_id",
            schema: "evaluation",
            table: "instructor_evaluation_responses",
            column: "form_version_id");

        migrationBuilder.CreateIndex(
            name: "IX_instructor_profiles_computer_level_id",
            schema: "people",
            table: "instructor_profiles",
            column: "computer_level_id");

        migrationBuilder.CreateIndex(
            name: "IX_instructor_profiles_education_id",
            schema: "people",
            table: "instructor_profiles",
            column: "education_id");

        migrationBuilder.CreateIndex(
            name: "IX_instructor_profiles_employment_status_id",
            schema: "people",
            table: "instructor_profiles",
            column: "employment_status_id");

        migrationBuilder.CreateIndex(
            name: "IX_instructor_profiles_job_id",
            schema: "people",
            table: "instructor_profiles",
            column: "job_id");

        migrationBuilder.CreateIndex(
            name: "IX_instructor_profiles_person_id",
            schema: "people",
            table: "instructor_profiles",
            column: "person_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_learner_profiles_education_id",
            schema: "people",
            table: "learner_profiles",
            column: "education_id");

        migrationBuilder.CreateIndex(
            name: "IX_learner_profiles_person_id",
            schema: "people",
            table: "learner_profiles",
            column: "person_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_learner_restrictions_category_id",
            schema: "people",
            table: "learner_restrictions",
            column: "category_id");

        migrationBuilder.CreateIndex(
            name: "IX_learner_restrictions_learner_id_status",
            schema: "people",
            table: "learner_restrictions",
            columns: new[] { "learner_id", "status" });

        migrationBuilder.CreateIndex(
            name: "IX_learner_restrictions_requested_by",
            schema: "people",
            table: "learner_restrictions",
            column: "requested_by");

        migrationBuilder.CreateIndex(
            name: "IX_notification_jobs_operation_key",
            schema: "integration",
            table: "notification_jobs",
            column: "operation_key",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_notification_jobs_recipient_person_id",
            schema: "integration",
            table: "notification_jobs",
            column: "recipient_person_id");

        migrationBuilder.CreateIndex(
            name: "IX_notification_jobs_status_available_at",
            schema: "integration",
            table: "notification_jobs",
            columns: new[] { "status", "available_at" });

        migrationBuilder.CreateIndex(
            name: "IX_outbox_messages_published_at_available_at",
            schema: "integration",
            table: "outbox_messages",
            columns: new[] { "published_at", "available_at" });

        migrationBuilder.CreateIndex(
            name: "IX_payment_events_intent_id",
            schema: "finance",
            table: "payment_events",
            column: "intent_id");

        migrationBuilder.CreateIndex(
            name: "IX_payment_events_provider_external_event_id",
            schema: "finance",
            table: "payment_events",
            columns: new[] { "provider", "external_event_id" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_payment_intents_operation_key",
            schema: "finance",
            table: "payment_intents",
            column: "operation_key",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_payment_intents_sale_id_currency",
            schema: "finance",
            table: "payment_intents",
            columns: new[] { "sale_id", "currency" });

        migrationBuilder.CreateIndex(
            name: "IX_permissions_code",
            schema: "identity",
            table: "permissions",
            column: "code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_persons_national_id_digest",
            schema: "people",
            table: "persons",
            column: "national_id_digest",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_pos_terminals_bank_account_id",
            schema: "finance",
            table: "pos_terminals",
            column: "bank_account_id");

        migrationBuilder.CreateIndex(
            name: "IX_pos_terminals_provider_terminal_code",
            schema: "finance",
            table: "pos_terminals",
            columns: new[] { "provider", "terminal_code" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_qualifications_education_id",
            schema: "people",
            table: "qualifications",
            column: "education_id");

        migrationBuilder.CreateIndex(
            name: "IX_qualifications_instructor_id",
            schema: "people",
            table: "qualifications",
            column: "instructor_id");

        migrationBuilder.CreateIndex(
            name: "IX_questions_form_version_id_position",
            schema: "evaluation",
            table: "questions",
            columns: new[] { "form_version_id", "position" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_redemption_events_assignment_id_sale_id",
            schema: "finance",
            table: "redemption_events",
            columns: new[] { "assignment_id", "sale_id" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_redemption_events_operation_key",
            schema: "finance",
            table: "redemption_events",
            column: "operation_key",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_redemption_events_sale_id",
            schema: "finance",
            table: "redemption_events",
            column: "sale_id");

        migrationBuilder.CreateIndex(
            name: "IX_registration_links_course_id",
            schema: "academic",
            table: "registration_links",
            column: "course_id");

        migrationBuilder.CreateIndex(
            name: "IX_registration_links_slug",
            schema: "academic",
            table: "registration_links",
            column: "slug",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_request_lines_book_id",
            schema: "inventory",
            table: "request_lines",
            column: "book_id");

        migrationBuilder.CreateIndex(
            name: "IX_request_lines_request_id_book_id",
            schema: "inventory",
            table: "request_lines",
            columns: new[] { "request_id", "book_id" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_reservations_sale_line_id",
            schema: "inventory",
            table: "reservations",
            column: "sale_line_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_reservations_sale_line_id_stock_id",
            schema: "inventory",
            table: "reservations",
            columns: new[] { "sale_line_id", "stock_id" });

        migrationBuilder.CreateIndex(
            name: "IX_reservations_stock_id_status",
            schema: "inventory",
            table: "reservations",
            columns: new[] { "stock_id", "status" });

        migrationBuilder.CreateIndex(
            name: "IX_restriction_categories_code",
            schema: "people",
            table: "restriction_categories",
            column: "code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_restriction_decisions_restriction_id",
            schema: "people",
            table: "restriction_decisions",
            column: "restriction_id");

        migrationBuilder.CreateIndex(
            name: "IX_restriction_decisions_reviewer_id",
            schema: "people",
            table: "restriction_decisions",
            column: "reviewer_id");

        migrationBuilder.CreateIndex(
            name: "IX_role_permissions_permission_id",
            schema: "identity",
            table: "role_permissions",
            column: "permission_id");

        migrationBuilder.CreateIndex(
            name: "IX_role_permissions_role_id_permission_id",
            schema: "identity",
            table: "role_permissions",
            columns: new[] { "role_id", "permission_id" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_roles_code",
            schema: "identity",
            table: "roles",
            column: "code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_sale_lines_book_id",
            schema: "inventory",
            table: "sale_lines",
            column: "book_id");

        migrationBuilder.CreateIndex(
            name: "IX_sale_lines_center_id",
            schema: "inventory",
            table: "sale_lines",
            column: "center_id");

        migrationBuilder.CreateIndex(
            name: "IX_sale_lines_sale_id_book_id",
            schema: "inventory",
            table: "sale_lines",
            columns: new[] { "sale_id", "book_id" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_sale_lines_sale_id_center_id",
            schema: "inventory",
            table: "sale_lines",
            columns: new[] { "sale_id", "center_id" });

        migrationBuilder.CreateIndex(
            name: "IX_sale_lines_stock_id_center_id_book_id",
            schema: "inventory",
            table: "sale_lines",
            columns: new[] { "stock_id", "center_id", "book_id" });

        migrationBuilder.CreateIndex(
            name: "IX_sales_buyer_person_id",
            schema: "inventory",
            table: "sales",
            column: "buyer_person_id");

        migrationBuilder.CreateIndex(
            name: "IX_sales_center_id_created_at_utc",
            schema: "inventory",
            table: "sales",
            columns: new[] { "center_id", "created_at_utc" });

        migrationBuilder.CreateIndex(
            name: "IX_sales_center_id_sale_number",
            schema: "inventory",
            table: "sales",
            columns: new[] { "center_id", "sale_number" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_sales_operation_key",
            schema: "inventory",
            table: "sales",
            column: "operation_key",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_sales_seller_id",
            schema: "inventory",
            table: "sales",
            column: "seller_id");

        migrationBuilder.CreateIndex(
            name: "IX_scope_grants_account_id_revoked_at",
            schema: "identity",
            table: "scope_grants",
            columns: new[] { "account_id", "revoked_at" });

        migrationBuilder.CreateIndex(
            name: "IX_scope_grants_center_id",
            schema: "identity",
            table: "scope_grants",
            column: "center_id");

        migrationBuilder.CreateIndex(
            name: "IX_scope_grants_granted_by",
            schema: "identity",
            table: "scope_grants",
            column: "granted_by");

        migrationBuilder.CreateIndex(
            name: "IX_scope_grants_role_id",
            schema: "identity",
            table: "scope_grants",
            column: "role_id");

        migrationBuilder.CreateIndex(
            name: "IX_scope_grants_unit_id",
            schema: "identity",
            table: "scope_grants",
            column: "unit_id");

        migrationBuilder.CreateIndex(
            name: "IX_secret_refs_provider_secret_locator",
            schema: "integration",
            table: "secret_refs",
            columns: new[] { "provider", "secret_locator" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_session_conflicts_conflicting_session_id",
            schema: "academic",
            table: "session_conflicts",
            column: "conflicting_session_id");

        migrationBuilder.CreateIndex(
            name: "IX_session_conflicts_resolved_by",
            schema: "academic",
            table: "session_conflicts",
            column: "resolved_by");

        migrationBuilder.CreateIndex(
            name: "IX_session_conflicts_session_id_conflicting_session_id_conflic~",
            schema: "academic",
            table: "session_conflicts",
            columns: new[] { "session_id", "conflicting_session_id", "conflict_type" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_sessions_account_id_revoked_at",
            schema: "identity",
            table: "sessions",
            columns: new[] { "account_id", "revoked_at" });

        migrationBuilder.CreateIndex(
            name: "IX_sessions_session_digest",
            schema: "identity",
            table: "sessions",
            column: "session_digest",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_stock_movements_actor_id",
            schema: "inventory",
            table: "stock_movements",
            column: "actor_id");

        migrationBuilder.CreateIndex(
            name: "IX_stock_movements_allocation_line_id_stock_id",
            schema: "inventory",
            table: "stock_movements",
            columns: new[] { "allocation_line_id", "stock_id" });

        migrationBuilder.CreateIndex(
            name: "IX_stock_movements_amendment_id",
            schema: "inventory",
            table: "stock_movements",
            column: "amendment_id");

        migrationBuilder.CreateIndex(
            name: "IX_stock_movements_operation_key",
            schema: "inventory",
            table: "stock_movements",
            column: "operation_key",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_stock_movements_sale_line_id_stock_id",
            schema: "inventory",
            table: "stock_movements",
            columns: new[] { "sale_line_id", "stock_id" });

        migrationBuilder.CreateIndex(
            name: "IX_stock_movements_stock_id_created_at_utc",
            schema: "inventory",
            table: "stock_movements",
            columns: new[] { "stock_id", "created_at_utc" });

        migrationBuilder.CreateIndex(
            name: "IX_student_profiles_learner_id",
            schema: "people",
            table: "student_profiles",
            column: "learner_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_survey_answers_form_version_id",
            schema: "evaluation",
            table: "survey_answers",
            column: "form_version_id");

        migrationBuilder.CreateIndex(
            name: "IX_survey_answers_option_id_question_id",
            schema: "evaluation",
            table: "survey_answers",
            columns: new[] { "option_id", "question_id" });

        migrationBuilder.CreateIndex(
            name: "IX_survey_answers_question_id_form_version_id",
            schema: "evaluation",
            table: "survey_answers",
            columns: new[] { "question_id", "form_version_id" });

        migrationBuilder.CreateIndex(
            name: "IX_survey_answers_response_id_form_version_id",
            schema: "evaluation",
            table: "survey_answers",
            columns: new[] { "response_id", "form_version_id" });

        migrationBuilder.CreateIndex(
            name: "IX_survey_answers_response_id_question_id",
            schema: "evaluation",
            table: "survey_answers",
            columns: new[] { "response_id", "question_id" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_survey_responses_assignment_id_course_id",
            schema: "evaluation",
            table: "survey_responses",
            columns: new[] { "assignment_id", "course_id" });

        migrationBuilder.CreateIndex(
            name: "IX_survey_responses_assignment_id_form_version_id",
            schema: "evaluation",
            table: "survey_responses",
            columns: new[] { "assignment_id", "form_version_id" });

        migrationBuilder.CreateIndex(
            name: "IX_survey_responses_assignment_id_learner_id",
            schema: "evaluation",
            table: "survey_responses",
            columns: new[] { "assignment_id", "learner_id" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_survey_responses_course_id_learner_id",
            schema: "evaluation",
            table: "survey_responses",
            columns: new[] { "course_id", "learner_id" });

        migrationBuilder.CreateIndex(
            name: "IX_survey_responses_form_version_id",
            schema: "evaluation",
            table: "survey_responses",
            column: "form_version_id");

        migrationBuilder.CreateIndex(
            name: "IX_survey_responses_learner_id",
            schema: "evaluation",
            table: "survey_responses",
            column: "learner_id");

        migrationBuilder.CreateIndex(
            name: "IX_target_breakdowns_target_id_education_type_contract_type_de~",
            schema: "planning",
            table: "target_breakdowns",
            columns: new[] { "target_id", "education_type", "contract_type", "delivery_type" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_tax_brackets_rule_id_lower_bound",
            schema: "finance",
            table: "tax_brackets",
            columns: new[] { "rule_id", "lower_bound" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_term_schedule_links_slug",
            schema: "academic",
            table: "term_schedule_links",
            column: "slug",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_term_schedule_links_term_id",
            schema: "academic",
            table: "term_schedule_links",
            column: "term_id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "account_security_events",
            schema: "identity");

        migrationBuilder.DropTable(
            name: "account_states",
            schema: "identity");

        migrationBuilder.DropTable(
            name: "activation_challenges",
            schema: "identity");

        migrationBuilder.DropTable(
            name: "application_decisions",
            schema: "people");

        migrationBuilder.DropTable(
            name: "approval_decisions",
            schema: "inventory");

        migrationBuilder.DropTable(
            name: "calendar_rule_days",
            schema: "academic");

        migrationBuilder.DropTable(
            name: "classroom_availability_slots",
            schema: "academic");

        migrationBuilder.DropTable(
            name: "conversion_events",
            schema: "people");

        migrationBuilder.DropTable(
            name: "discount_limits",
            schema: "finance");

        migrationBuilder.DropTable(
            name: "examiner_assignments",
            schema: "people");

        migrationBuilder.DropTable(
            name: "external_sync_jobs",
            schema: "integration");

        migrationBuilder.DropTable(
            name: "gateway_configs",
            schema: "finance");

        migrationBuilder.DropTable(
            name: "idempotency_records",
            schema: "integration");

        migrationBuilder.DropTable(
            name: "inbox_messages",
            schema: "integration");

        migrationBuilder.DropTable(
            name: "instructor_availability_slots",
            schema: "academic");

        migrationBuilder.DropTable(
            name: "instructor_bank_refs",
            schema: "people");

        migrationBuilder.DropTable(
            name: "instructor_evaluation_answers",
            schema: "evaluation");

        migrationBuilder.DropTable(
            name: "notification_jobs",
            schema: "integration");

        migrationBuilder.DropTable(
            name: "outbox_messages",
            schema: "integration");

        migrationBuilder.DropTable(
            name: "payment_events",
            schema: "finance");

        migrationBuilder.DropTable(
            name: "pos_terminals",
            schema: "finance");

        migrationBuilder.DropTable(
            name: "qualifications",
            schema: "people");

        migrationBuilder.DropTable(
            name: "redemption_events",
            schema: "finance");

        migrationBuilder.DropTable(
            name: "registration_links",
            schema: "academic");

        migrationBuilder.DropTable(
            name: "request_lines",
            schema: "inventory");

        migrationBuilder.DropTable(
            name: "reservations",
            schema: "inventory");

        migrationBuilder.DropTable(
            name: "restriction_decisions",
            schema: "people");

        migrationBuilder.DropTable(
            name: "role_permissions",
            schema: "identity");

        migrationBuilder.DropTable(
            name: "scope_grants",
            schema: "identity");

        migrationBuilder.DropTable(
            name: "session_conflicts",
            schema: "academic");

        migrationBuilder.DropTable(
            name: "sessions",
            schema: "identity");

        migrationBuilder.DropTable(
            name: "stock_movements",
            schema: "inventory");

        migrationBuilder.DropTable(
            name: "student_profiles",
            schema: "people");

        migrationBuilder.DropTable(
            name: "survey_answers",
            schema: "evaluation");

        migrationBuilder.DropTable(
            name: "target_breakdowns",
            schema: "planning");

        migrationBuilder.DropTable(
            name: "tax_brackets",
            schema: "finance");

        migrationBuilder.DropTable(
            name: "term_schedule_links",
            schema: "academic");

        migrationBuilder.DropTable(
            name: "calendar_rules",
            schema: "academic");

        migrationBuilder.DropTable(
            name: "instructor_applications",
            schema: "people");

        migrationBuilder.DropTable(
            name: "secret_refs",
            schema: "integration");

        migrationBuilder.DropTable(
            name: "instructor_evaluation_responses",
            schema: "evaluation");

        migrationBuilder.DropTable(
            name: "payment_intents",
            schema: "finance");

        migrationBuilder.DropTable(
            name: "bank_accounts",
            schema: "finance");

        migrationBuilder.DropTable(
            name: "discount_assignments",
            schema: "finance");

        migrationBuilder.DropTable(
            name: "learner_restrictions",
            schema: "people");

        migrationBuilder.DropTable(
            name: "permissions",
            schema: "identity");

        migrationBuilder.DropTable(
            name: "roles",
            schema: "identity");

        migrationBuilder.DropTable(
            name: "class_sessions",
            schema: "academic");

        migrationBuilder.DropTable(
            name: "allocation_lines",
            schema: "inventory");

        migrationBuilder.DropTable(
            name: "amendments",
            schema: "inventory");

        migrationBuilder.DropTable(
            name: "sale_lines",
            schema: "inventory");

        migrationBuilder.DropTable(
            name: "answer_options",
            schema: "evaluation");

        migrationBuilder.DropTable(
            name: "survey_responses",
            schema: "evaluation");

        migrationBuilder.DropTable(
            name: "center_targets",
            schema: "planning");

        migrationBuilder.DropTable(
            name: "annual_compensation_rules",
            schema: "finance");

        migrationBuilder.DropTable(
            name: "instructor_evaluation_assignments",
            schema: "evaluation");

        migrationBuilder.DropTable(
            name: "discount_import_batches",
            schema: "finance");

        migrationBuilder.DropTable(
            name: "restriction_categories",
            schema: "people");

        migrationBuilder.DropTable(
            name: "allocations",
            schema: "inventory");

        migrationBuilder.DropTable(
            name: "center_stock",
            schema: "inventory");

        migrationBuilder.DropTable(
            name: "sales",
            schema: "inventory");

        migrationBuilder.DropTable(
            name: "questions",
            schema: "evaluation");

        migrationBuilder.DropTable(
            name: "course_survey_assignments",
            schema: "evaluation");

        migrationBuilder.DropTable(
            name: "enrollments",
            schema: "academic");

        migrationBuilder.DropTable(
            name: "course_instructors",
            schema: "academic");

        migrationBuilder.DropTable(
            name: "discount_policy_versions",
            schema: "finance");

        migrationBuilder.DropTable(
            name: "book_requests",
            schema: "inventory");

        migrationBuilder.DropTable(
            name: "form_versions",
            schema: "evaluation");

        migrationBuilder.DropTable(
            name: "learner_profiles",
            schema: "people");

        migrationBuilder.DropTable(
            name: "courses",
            schema: "academic");

        migrationBuilder.DropTable(
            name: "instructor_profiles",
            schema: "people");

        migrationBuilder.DropTable(
            name: "discount_policies",
            schema: "finance");

        migrationBuilder.DropTable(
            name: "accounts",
            schema: "identity");

        migrationBuilder.DropTable(
            name: "forms",
            schema: "evaluation");

        migrationBuilder.DropTable(
            name: "course_definitions",
            schema: "academic");

        migrationBuilder.DropTable(
            name: "persons",
            schema: "people");
    }
}
