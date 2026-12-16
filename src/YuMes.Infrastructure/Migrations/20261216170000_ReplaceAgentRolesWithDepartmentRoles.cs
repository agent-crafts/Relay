using Microsoft.EntityFrameworkCore.Migrations;

namespace YuMes.Infrastructure.Migrations;

public partial class ReplaceAgentRolesWithDepartmentRoles : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropCheckConstraint(name: "ck_agents_role", table: "agents");

        // Old role IDs are retired. Preserve agent identities and all related records.
        migrationBuilder.Sql("""
            UPDATE agents
            SET role = CASE role
                WHEN 0 THEN 10
                WHEN 1 THEN 10
                WHEN 2 THEN 11
                WHEN 3 THEN 13
                WHEN 4 THEN 8
                WHEN 5 THEN 8
                WHEN 6 THEN 12
                WHEN 7 THEN 8
            END
            WHERE role BETWEEN 0 AND 7;
            """);

        migrationBuilder.AddCheckConstraint(
            name: "ck_agents_role",
            table: "agents",
            sql: "role IN (8,9,10,11,12,13)");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
        => throw new System.NotSupportedException(
            "Agent role consolidation is irreversible. Restore a pre-migration backup to roll back.");
}
