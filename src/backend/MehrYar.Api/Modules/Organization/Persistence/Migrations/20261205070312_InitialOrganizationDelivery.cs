using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MehrYar.Api.Modules.Organization.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261205070312_InitialOrganizationDelivery : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "organization");

        migrationBuilder.CreateTable(
            name: "units",
            schema: "organization",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                head_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                economic_id = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                phone = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                fax = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                postal_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                email = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: true),
                website = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                social_links = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                address = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                is_active = table.Column<bool>(type: "boolean", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_units", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "centers",
            schema: "organization",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                unit_id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                manager_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                manager_phone = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                phone = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                fax = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                email = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: true),
                social_links = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                address = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                is_active = table.Column<bool>(type: "boolean", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_centers", x => x.id);
                table.ForeignKey(
                    name: "FK_centers_units_unit_id",
                    column: x => x.unit_id,
                    principalSchema: "organization",
                    principalTable: "units",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "buildings",
            schema: "organization",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                center_id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                ownership = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                ownership_notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                phone = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                fax = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                postal_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                street_number = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                map_coordinates = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                address = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                is_active = table.Column<bool>(type: "boolean", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_buildings", x => x.id);
                table.ForeignKey(
                    name: "FK_buildings_centers_center_id",
                    column: x => x.center_id,
                    principalSchema: "organization",
                    principalTable: "centers",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "classrooms",
            schema: "organization",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                building_id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                classroom_type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                floor = table.Column<int>(type: "integer", nullable: false),
                capacity = table.Column<int>(type: "integer", nullable: false),
                extra_seats = table.Column<int>(type: "integer", nullable: true),
                board_type = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: true),
                board_size = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                projector = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                cooling = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: true),
                heating = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: true),
                tv_count = table.Column<int>(type: "integer", nullable: true),
                tv_inches = table.Column<int>(type: "integer", nullable: true),
                computer_count = table.Column<int>(type: "integer", nullable: true),
                computer_specs = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                conference_capacity = table.Column<int>(type: "integer", nullable: true),
                equipment_notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                availability_notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                is_active = table.Column<bool>(type: "boolean", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_classrooms", x => x.id);
                table.ForeignKey(
                    name: "FK_classrooms_buildings_building_id",
                    column: x => x.building_id,
                    principalSchema: "organization",
                    principalTable: "buildings",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_buildings_center_id",
            schema: "organization",
            table: "buildings",
            column: "center_id");

        migrationBuilder.CreateIndex(
            name: "IX_buildings_name",
            schema: "organization",
            table: "buildings",
            column: "name");

        migrationBuilder.CreateIndex(
            name: "IX_centers_name",
            schema: "organization",
            table: "centers",
            column: "name");

        migrationBuilder.CreateIndex(
            name: "IX_centers_unit_id",
            schema: "organization",
            table: "centers",
            column: "unit_id");

        migrationBuilder.CreateIndex(
            name: "IX_classrooms_building_id",
            schema: "organization",
            table: "classrooms",
            column: "building_id");

        migrationBuilder.CreateIndex(
            name: "IX_classrooms_name",
            schema: "organization",
            table: "classrooms",
            column: "name");

        migrationBuilder.CreateIndex(
            name: "IX_units_name",
            schema: "organization",
            table: "units",
            column: "name");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "classrooms",
            schema: "organization");

        migrationBuilder.DropTable(
            name: "buildings",
            schema: "organization");

        migrationBuilder.DropTable(
            name: "centers",
            schema: "organization");

        migrationBuilder.DropTable(
            name: "units",
            schema: "organization");
    }
}
