using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MehrYar.Api.Modules.Catalog.Migrations;

/// <inheritdoc />
public partial class _20261207000002_InitialCatalog : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "catalog");

        migrationBuilder.CreateSequence<int>(
            name: "term_code_seq",
            schema: "catalog",
            startValue: 10000L,
            minValue: 10000L,
            maxValue: 99999L);

        migrationBuilder.CreateTable(
            name: "acquaintance_defs",
            schema: "catalog",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                section = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                is_archived = table.Column<bool>(type: "boolean", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                version = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_acquaintance_defs", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "certificate_types",
            schema: "catalog",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                section = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                is_archived = table.Column<bool>(type: "boolean", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                version = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                code = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_certificate_types", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "edu_groups",
            schema: "catalog",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                section = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                is_archived = table.Column<bool>(type: "boolean", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                version = table.Column<Guid>(type: "uuid", nullable: false),
                code = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                name = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_edu_groups", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "education_defs",
            schema: "catalog",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                section = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                is_archived = table.Column<bool>(type: "boolean", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                version = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                desc = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_education_defs", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "employment_insurance",
            schema: "catalog",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                section = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                is_archived = table.Column<bool>(type: "boolean", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                version = table.Column<Guid>(type: "uuid", nullable: false),
                dictname = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                dictdesc = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_employment_insurance", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "grading_patterns",
            schema: "catalog",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                section = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                is_archived = table.Column<bool>(type: "boolean", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                version = table.Column<Guid>(type: "uuid", nullable: false),
                gptitle = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                gpmax = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                gppass = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                method = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                inputs = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_grading_patterns", x => x.id);
                table.CheckConstraint("ck_grading_patterns_gpmax_nonnegative", "gpmax >= 0");
                table.CheckConstraint("ck_grading_patterns_gppass_nonnegative", "gppass >= 0");
                table.CheckConstraint("ck_grading_patterns_pass_range", "gppass <= gpmax AND gpmax > 0");
            });

        migrationBuilder.CreateTable(
            name: "job_defs",
            schema: "catalog",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                section = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                is_archived = table.Column<bool>(type: "boolean", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                version = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                desc = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_job_defs", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "objection_defs",
            schema: "catalog",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                section = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                is_archived = table.Column<bool>(type: "boolean", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                version = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_objection_defs", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "terms",
            schema: "catalog",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                section = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                is_archived = table.Column<bool>(type: "boolean", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                version = table.Column<Guid>(type: "uuid", nullable: false),
                tcenter = table.Column<Guid>(type: "uuid", nullable: false),
                tyear = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                tseason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                tname = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                tlock = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                visible = table.Column<bool>(type: "boolean", nullable: false),
                hidden = table.Column<bool>(type: "boolean", nullable: false),
                term_code = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "nextval('catalog.term_code_seq')")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_terms", x => x.id);
                table.CheckConstraint("ck_terms_code_range", "term_code BETWEEN 10000 AND 99999");
                table.ForeignKey(
                    name: "FK_terms_centers_tcenter",
                    column: x => x.tcenter,
                    principalSchema: "organization",
                    principalTable: "centers",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "books_list",
            schema: "catalog",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                section = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                is_archived = table.Column<bool>(type: "boolean", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                version = table.Column<Guid>(type: "uuid", nullable: false),
                code = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                group = table.Column<Guid>(type: "uuid", nullable: true),
                faname = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                enname = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                type = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                buyprice = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                sellprice = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_books_list", x => x.id);
                table.CheckConstraint("ck_books_list_buyprice_nonnegative", "buyprice >= 0");
                table.CheckConstraint("ck_books_list_sellprice_nonnegative", "sellprice >= 0");
                table.ForeignKey(
                    name: "FK_books_list_edu_groups_group",
                    column: x => x.group,
                    principalSchema: "catalog",
                    principalTable: "edu_groups",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_acquaintance_defs_section_name",
            schema: "catalog",
            table: "acquaintance_defs",
            columns: new[] { "section", "name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_books_list_code",
            schema: "catalog",
            table: "books_list",
            column: "code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_books_list_group",
            schema: "catalog",
            table: "books_list",
            column: "group");

        migrationBuilder.CreateIndex(
            name: "IX_certificate_types_section_name",
            schema: "catalog",
            table: "certificate_types",
            columns: new[] { "section", "name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_edu_groups_code",
            schema: "catalog",
            table: "edu_groups",
            column: "code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_education_defs_section_name",
            schema: "catalog",
            table: "education_defs",
            columns: new[] { "section", "name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_employment_insurance_section_dictname",
            schema: "catalog",
            table: "employment_insurance",
            columns: new[] { "section", "dictname" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_job_defs_section_name",
            schema: "catalog",
            table: "job_defs",
            columns: new[] { "section", "name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_objection_defs_section_name",
            schema: "catalog",
            table: "objection_defs",
            columns: new[] { "section", "name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_terms_tcenter_tyear_tseason_tname",
            schema: "catalog",
            table: "terms",
            columns: new[] { "tcenter", "tyear", "tseason", "tname" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_terms_term_code",
            schema: "catalog",
            table: "terms",
            column: "term_code",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "acquaintance_defs",
            schema: "catalog");

        migrationBuilder.DropTable(
            name: "books_list",
            schema: "catalog");

        migrationBuilder.DropTable(
            name: "certificate_types",
            schema: "catalog");

        migrationBuilder.DropTable(
            name: "education_defs",
            schema: "catalog");

        migrationBuilder.DropTable(
            name: "employment_insurance",
            schema: "catalog");

        migrationBuilder.DropTable(
            name: "grading_patterns",
            schema: "catalog");

        migrationBuilder.DropTable(
            name: "job_defs",
            schema: "catalog");

        migrationBuilder.DropTable(
            name: "objection_defs",
            schema: "catalog");

        migrationBuilder.DropTable(
            name: "terms",
            schema: "catalog");

        migrationBuilder.DropTable(
            name: "edu_groups",
            schema: "catalog");

        migrationBuilder.DropSequence(
            name: "term_code_seq",
            schema: "catalog");
    }
}
