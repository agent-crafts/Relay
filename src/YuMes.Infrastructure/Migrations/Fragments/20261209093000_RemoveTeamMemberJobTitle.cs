using Microsoft.EntityFrameworkCore.Migrations;

namespace YuMes.Infrastructure.Migrations;

internal static class RemoveTeamMemberJobTitle
{
    internal static void Up(MigrationBuilder migrationBuilder) =>
        migrationBuilder.DropColumn(name: "job_title", table: "team_members");

    internal static void Down(MigrationBuilder migrationBuilder) =>
        migrationBuilder.AddColumn<string>(
            name: "job_title", table: "team_members", type: "character varying(100)",
            maxLength: 100, nullable: false, defaultValue: "");
}
