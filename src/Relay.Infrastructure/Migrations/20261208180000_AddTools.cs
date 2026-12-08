using Microsoft.EntityFrameworkCore.Migrations;

namespace Relay.Infrastructure.Migrations;

public partial class AddTools : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "tools",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                display_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                type = table.Column<int>(type: "integer", nullable: false),
                status = table.Column<int>(type: "integer", nullable: false),
                normalized_name = table.Column<string>(type: "text", nullable: true, computedColumnSql: "lower(name)", stored: true),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                deleted_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                created_by = table.Column<Guid>(type: "uuid", nullable: true),
                updated_by = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_tools", x => x.id);
                table.CheckConstraint("ck_tools_type", "type IN (0,1)");
                table.CheckConstraint("ck_tools_status", "status IN (0,1)");
            });
        migrationBuilder.CreateIndex("ux_tools_name", "tools", "normalized_name", unique: true);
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

        migrationBuilder.Sql("""
            INSERT INTO tools (id, name, display_name, description, type, status, created_at_utc)
            VALUES ('e5c726a3-83df-49f0-82c1-fd2f97a1b501', 'list_engineering_agents',
                'List Engineering Agents',
                'Lists configured Relay agents with their IDs, names, roles, descriptions and configuration status. Does not indicate duty or workload availability.',
                0, 0, TIMESTAMPTZ '2026-12-08 19:00:00+00')
            ON CONFLICT (normalized_name) DO NOTHING;
            """);

        migrationBuilder.Sql("""
            INSERT INTO agent_tools (id, agent_id, tool_id, created_at_utc)
            SELECT gen_random_uuid(), a.id, t.id, CURRENT_TIMESTAMP
            FROM agents a CROSS JOIN tools t
            WHERE a.role = 0 AND a.deleted_at_utc IS NULL
                AND t.name = 'list_engineering_agents' AND t.type = 0 AND t.deleted_at_utc IS NULL;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("agent_tools");
        migrationBuilder.DropTable("tool_permissions");
        migrationBuilder.DropTable("tools");
    }
}
