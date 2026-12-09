using Microsoft.EntityFrameworkCore.Migrations;

namespace Relay.Infrastructure.Migrations;

public partial class RemoveTeamMemberJobTitle : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) =>
        migrationBuilder.DropColumn(name: "job_title", table: "team_members");

    protected override void Down(MigrationBuilder migrationBuilder) =>
        migrationBuilder.AddColumn<string>(
            name: "job_title", table: "team_members", type: "character varying(100)",
            maxLength: 100, nullable: false, defaultValue: "");
}
