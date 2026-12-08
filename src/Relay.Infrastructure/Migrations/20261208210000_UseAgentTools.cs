using Microsoft.EntityFrameworkCore.Migrations;
namespace Relay.Infrastructure.Migrations;

public partial class UseAgentTools : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            CREATE TABLE agent_tools (
                id uuid NOT NULL CONSTRAINT pk_agent_tools PRIMARY KEY,
                agent_id uuid NOT NULL REFERENCES agents(id) ON DELETE CASCADE,
                tool_id uuid NOT NULL REFERENCES tools(id) ON DELETE CASCADE,
                created_at_utc timestamptz NOT NULL,
                created_by uuid NULL,
                updated_at_utc timestamptz NULL,
                updated_by uuid NULL
            );
            CREATE UNIQUE INDEX ux_agent_tools_agent_tool ON agent_tools(agent_id, tool_id);
            CREATE INDEX "IX_agent_tools_tool_id" ON agent_tools(tool_id);
            INSERT INTO agent_tools (id, agent_id, tool_id, created_at_utc, created_by)
            SELECT gen_random_uuid(), a.id, p.tool_id, p.created_at_utc, p.created_by
            FROM tool_permissions p JOIN agents a ON a.role = p.role
            JOIN tools t ON t.id = p.tool_id
            WHERE a.deleted_at_utc IS NULL AND t.deleted_at_utc IS NULL;
            DROP TABLE tool_permissions;
            ALTER TABLE agent_tools RENAME CONSTRAINT agent_tools_agent_id_fkey TO "FK_agent_tools_agents_agent_id";
            ALTER TABLE agent_tools RENAME CONSTRAINT agent_tools_tool_id_fkey TO "FK_agent_tools_tools_tool_id";
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
        => throw new NotSupportedException("Agent-specific assignments cannot safely be converted back into role grants.");
}
