using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Relay.Infrastructure.Migrations;

public partial class ScopeTeamMembersToProjects : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(name: "project_id", table: "team_members", type: "uuid", nullable: true);
        migrationBuilder.CreateIndex(name: "IX_team_members_project_id", table: "team_members", column: "project_id");
        migrationBuilder.AddForeignKey(name: "FK_team_members_projects_project_id", table: "team_members", column: "project_id", principalTable: "projects", principalColumn: "id", onDelete: ReferentialAction.Restrict);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(name: "FK_team_members_projects_project_id", table: "team_members");
        migrationBuilder.DropIndex(name: "IX_team_members_project_id", table: "team_members");
        migrationBuilder.DropColumn(name: "project_id", table: "team_members");
    }
}
