using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace OrganizationManagement.Infra.Data.Sql.Commands.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "padin");

            migrationBuilder.CreateTable(
                name: "department",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    deleted = table.Column<bool>(type: "boolean", nullable: false),
                    title = table.Column<string>(type: "text", nullable: false),
                    created_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    created_date_time = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, comment: "زمان ایجاد"),
                    modified_by_user_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    modified_date_time = table.Column<DateTime>(type: "timestamp without time zone", nullable: true, comment: "زمان ویرایش"),
                    business_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_department", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "OutBoxEventItems",
                schema: "padin",
                columns: table => new
                {
                    out_box_event_item_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    event_id = table.Column<Guid>(type: "uuid", nullable: false),
                    accured_by_user_id = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    accured_on = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    aggregate_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    aggregate_type_name = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    aggregate_id = table.Column<string>(type: "text", nullable: false),
                    event_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    event_type_name = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    event_payload = table.Column<string>(type: "text", nullable: false),
                    trace_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    span_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    is_processed = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_out_box_event_items", x => x.out_box_event_item_id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_department_business_id",
                table: "department",
                column: "business_id",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "department");

            migrationBuilder.DropTable(
                name: "OutBoxEventItems",
                schema: "padin");
        }
    }
}
