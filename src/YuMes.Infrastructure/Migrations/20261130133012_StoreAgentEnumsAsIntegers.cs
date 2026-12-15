using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Relay.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class StoreAgentEnumsAsIntegers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_agents_role",
                table: "agents");

            migrationBuilder.DropCheckConstraint(
                name: "ck_agents_status",
                table: "agents");

            migrationBuilder.DropIndex(
                name: "one_active_version_per_agent",
                table: "agent_versions");

            migrationBuilder.DropCheckConstraint(
                name: "ck_agent_versions_activation",
                table: "agent_versions");

            migrationBuilder.DropCheckConstraint(
                name: "ck_agent_versions_status",
                table: "agent_versions");

            migrationBuilder.Sql("""
                ALTER TABLE agents
                    ALTER COLUMN role TYPE integer USING (CASE role
                        WHEN 'architect' THEN 0 WHEN 'coder' THEN 1 WHEN 'qa' THEN 2 WHEN 'reviewer' THEN 3
                        WHEN 'researcher' THEN 4 WHEN 'docs' THEN 5 WHEN 'devops' THEN 6 WHEN 'planner' THEN 7 END),
                    ALTER COLUMN status TYPE integer USING (CASE status WHEN 'active' THEN 0 WHEN 'disabled' THEN 1 END);
                ALTER TABLE agent_versions
                    ALTER COLUMN status TYPE integer USING (CASE status WHEN 'draft' THEN 0 WHEN 'active' THEN 1 WHEN 'archived' THEN 2 END);
                """);

            migrationBuilder.AddCheckConstraint(
                name: "ck_agents_role",
                table: "agents",
                sql: "role IN (0,1,2,3,4,5,6,7)");

            migrationBuilder.AddCheckConstraint(
                name: "ck_agents_status",
                table: "agents",
                sql: "status IN (0,1)");

            migrationBuilder.CreateIndex(
                name: "one_active_version_per_agent",
                table: "agent_versions",
                column: "agent_id",
                unique: true,
                filter: "status = 1");

            migrationBuilder.AddCheckConstraint(
                name: "ck_agent_versions_activation",
                table: "agent_versions",
                sql: "(status = 0 AND activated_at_utc IS NULL) OR (status <> 0 AND activated_at_utc IS NOT NULL AND lower(btrim(model)) NOT IN ('', 'unconfigured'))");

            migrationBuilder.AddCheckConstraint(
                name: "ck_agent_versions_status",
                table: "agent_versions",
                sql: "status IN (0,1,2)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_agents_role",
                table: "agents");

            migrationBuilder.DropCheckConstraint(
                name: "ck_agents_status",
                table: "agents");

            migrationBuilder.DropIndex(
                name: "one_active_version_per_agent",
                table: "agent_versions");

            migrationBuilder.DropCheckConstraint(
                name: "ck_agent_versions_activation",
                table: "agent_versions");

            migrationBuilder.DropCheckConstraint(
                name: "ck_agent_versions_status",
                table: "agent_versions");

            migrationBuilder.Sql("""
                ALTER TABLE agents
                    ALTER COLUMN role TYPE text USING (CASE role
                        WHEN 0 THEN 'architect' WHEN 1 THEN 'coder' WHEN 2 THEN 'qa' WHEN 3 THEN 'reviewer'
                        WHEN 4 THEN 'researcher' WHEN 5 THEN 'docs' WHEN 6 THEN 'devops' WHEN 7 THEN 'planner' END),
                    ALTER COLUMN status TYPE text USING (CASE status WHEN 0 THEN 'active' WHEN 1 THEN 'disabled' END);
                ALTER TABLE agent_versions
                    ALTER COLUMN status TYPE text USING (CASE status WHEN 0 THEN 'draft' WHEN 1 THEN 'active' WHEN 2 THEN 'archived' END);
                """);

            migrationBuilder.AddCheckConstraint(
                name: "ck_agents_role",
                table: "agents",
                sql: "role IN ('architect','coder','qa','reviewer','researcher','docs','devops','planner')");

            migrationBuilder.AddCheckConstraint(
                name: "ck_agents_status",
                table: "agents",
                sql: "status IN ('active','disabled')");

            migrationBuilder.CreateIndex(
                name: "one_active_version_per_agent",
                table: "agent_versions",
                column: "agent_id",
                unique: true,
                filter: "status = 'active'");

            migrationBuilder.AddCheckConstraint(
                name: "ck_agent_versions_activation",
                table: "agent_versions",
                sql: "(status = 'draft' AND activated_at_utc IS NULL) OR (status <> 'draft' AND activated_at_utc IS NOT NULL AND lower(btrim(model)) NOT IN ('', 'unconfigured'))");

            migrationBuilder.AddCheckConstraint(
                name: "ck_agent_versions_status",
                table: "agent_versions",
                sql: "status IN ('draft','active','archived')");
        }
    }
}
