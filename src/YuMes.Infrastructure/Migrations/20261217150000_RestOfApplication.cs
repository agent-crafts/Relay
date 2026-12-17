using Microsoft.EntityFrameworkCore.Migrations;

namespace YuMes.Infrastructure.Migrations;

public partial class RestOfApplication : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        AddAgents.Up(migrationBuilder);
        AddAgentVersions.Up(migrationBuilder);
        StoreAgentEnumsAsIntegers.Up(migrationBuilder);
        AddTeamDirectory.Up(migrationBuilder);
        AddProjects.Up(migrationBuilder);
        AddAuditActors.UpRest(migrationBuilder);
        StandardizeEntityConcurrency.Up(migrationBuilder);
        RemoveProjectMemberUpdateAudit.Up(migrationBuilder);
        ScopeTeamMembersToProjects.Up(migrationBuilder);
        AddTools.Up(migrationBuilder);
        AddDepartmentDescription.Up(migrationBuilder);
        RemoveTeamMemberJobTitle.Up(migrationBuilder);
        ReplaceAgentRolesWithDepartmentRoles.Up(migrationBuilder);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        ReplaceAgentRolesWithDepartmentRoles.Down(migrationBuilder);
        RemoveTeamMemberJobTitle.Down(migrationBuilder);
        AddDepartmentDescription.Down(migrationBuilder);
        AddTools.Down(migrationBuilder);
        ScopeTeamMembersToProjects.Down(migrationBuilder);
        RemoveProjectMemberUpdateAudit.Down(migrationBuilder);
        StandardizeEntityConcurrency.Down(migrationBuilder);
        AddAuditActors.DownRest(migrationBuilder);
        AddProjects.Down(migrationBuilder);
        AddTeamDirectory.Down(migrationBuilder);
        StoreAgentEnumsAsIntegers.Down(migrationBuilder);
        AddAgentVersions.Down(migrationBuilder);
        AddAgents.Down(migrationBuilder);
    }
}
