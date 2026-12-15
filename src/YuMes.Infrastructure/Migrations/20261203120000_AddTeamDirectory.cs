using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Relay.Infrastructure.Migrations;

public partial class AddTeamDirectory : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "departments",
            columns: table => new
            {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table => table.PrimaryKey("pk_departments", x => x.id));

        migrationBuilder.CreateTable(
            name: "team_members",
            columns: table => new
            {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    icon = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    job_title = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    additional_instructions = table.Column<string>(type: "character varying(20000)", maxLength: 20000, nullable: true),
                    agent_id = table.Column<Guid>(type: "uuid", nullable: false),
                    department_id = table.Column<Guid>(type: "uuid", nullable: false),
                    reports_to_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status = table.Column<int>(type: "integer", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_team_members", x => x.id);
                table.CheckConstraint("ck_team_members_status", "status IN (0,1,2,3,4,5)");
                table.CheckConstraint("ck_team_members_reporting", "reports_to_id <> id");
                table.CheckConstraint("ck_team_members_inactive", "is_active OR status = 0");
                table.ForeignKey("FK_team_members_agents_agent_id", x => x.agent_id, "agents", "id", onDelete: ReferentialAction.Restrict);
                table.ForeignKey("FK_team_members_departments_department_id", x => x.department_id, "departments", "id", onDelete: ReferentialAction.Restrict);
                table.ForeignKey("FK_team_members_team_members_reports_to_id", x => x.reports_to_id, "team_members", "id", onDelete: ReferentialAction.Restrict);
            });
        migrationBuilder.CreateIndex("IX_team_members_agent_id", "team_members", "agent_id");
        migrationBuilder.CreateIndex("IX_team_members_department_id", "team_members", "department_id");
        migrationBuilder.CreateIndex("IX_team_members_reports_to_id", "team_members", "reports_to_id");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("team_members");
        migrationBuilder.DropTable("departments");
    }
}
