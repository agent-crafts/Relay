using Microsoft.EntityFrameworkCore.Migrations;

namespace YuMes.Infrastructure.Migrations;

internal static class AddTools
{
    internal static void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            CREATE TABLE agent_tools (
                id uuid NOT NULL CONSTRAINT pk_agent_tools PRIMARY KEY,
                agent_id uuid NOT NULL CONSTRAINT "FK_agent_tools_agents_agent_id" REFERENCES agents(id) ON DELETE CASCADE,
                tool_id uuid NOT NULL CONSTRAINT "FK_agent_tools_tools_tool_id" REFERENCES tools(id) ON DELETE CASCADE,
                created_at_utc timestamptz NOT NULL,
                created_by uuid NULL
            );
            CREATE UNIQUE INDEX ux_agent_tools_agent_tool ON agent_tools(agent_id, tool_id);
            CREATE INDEX "IX_agent_tools_tool_id" ON agent_tools(tool_id);

            CREATE TABLE tool_permissions (
                id uuid NOT NULL CONSTRAINT pk_tool_permissions PRIMARY KEY,
                tool_id uuid NOT NULL CONSTRAINT "FK_tool_permissions_tools_tool_id" REFERENCES tools(id) ON DELETE CASCADE,
                role integer NOT NULL CONSTRAINT ck_tool_permissions_user_role CHECK (role IN (0,1,2)),
                created_at_utc timestamptz NOT NULL,
                created_by uuid NULL
            );
            CREATE UNIQUE INDEX ux_tool_permissions_tool_role ON tool_permissions(tool_id, role);
            """);
    }

    internal static void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("agent_tools");
        migrationBuilder.DropTable("tool_permissions");
    }
}
