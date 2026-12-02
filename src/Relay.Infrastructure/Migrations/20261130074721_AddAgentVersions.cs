using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Relay.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAgentVersions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "role",
                table: "agents",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AddColumn<string>(
                name: "description",
                table: "agents",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "status",
                table: "agents",
                type: "text",
                nullable: false,
                defaultValue: "active");

            migrationBuilder.Sql("""
                UPDATE agents
                SET description = 'Previous role: ' || role, status = 'disabled', role = 'planner'
                WHERE lower(btrim(role)) NOT IN ('architect','coder','qa','reviewer','researcher','docs','devops','planner',
                                                'coding','developer','research','chief of staff','coordinator');

                UPDATE agents SET role = CASE lower(btrim(role))
                    WHEN 'coding' THEN 'coder' WHEN 'developer' THEN 'coder' WHEN 'research' THEN 'researcher'
                    WHEN 'chief of staff' THEN 'planner' WHEN 'coordinator' THEN 'planner' ELSE lower(btrim(role)) END;

                DO $$ BEGIN
                    IF EXISTS (SELECT 1 FROM agents WHERE deleted_at_utc IS NULL GROUP BY lower(name) HAVING count(*) > 1) THEN
                        RAISE EXCEPTION 'Rename duplicate non-deleted agent names before applying AddAgentVersions (names are case-insensitive).';
                    END IF;
                END $$;
                ALTER TABLE agents ALTER COLUMN status DROP DEFAULT;
                """);

            migrationBuilder.AddColumn<string>(
                name: "normalized_name",
                table: "agents",
                type: "text",
                nullable: true,
                computedColumnSql: "lower(name)",
                stored: true);

            migrationBuilder.CreateTable(
                name: "agent_versions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    agent_id = table.Column<Guid>(type: "uuid", nullable: false),
                    version_number = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false),
                    instructions = table.Column<string>(type: "character varying(12000)", maxLength: 12000, nullable: false),
                    model = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    temperature = table.Column<decimal>(type: "numeric(3,2)", precision: 3, scale: 2, nullable: false),
                    activated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_agent_versions", x => x.id);
                    table.CheckConstraint("ck_agent_versions_activation", "(status = 'draft' AND activated_at_utc IS NULL) OR (status <> 'draft' AND activated_at_utc IS NOT NULL AND lower(btrim(model)) NOT IN ('', 'unconfigured'))");
                    table.CheckConstraint("ck_agent_versions_number", "version_number > 0");
                    table.CheckConstraint("ck_agent_versions_status", "status IN ('draft','active','archived')");
                    table.CheckConstraint("ck_agent_versions_temperature", "temperature BETWEEN 0 AND 1");
                    table.ForeignKey(
                        name: "FK_agent_versions_agents_agent_id",
                        column: x => x.agent_id,
                        principalTable: "agents",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            // No provider/model was configured in the old schema. Keep the instructions in a non-activatable draft.
            migrationBuilder.Sql("""
                INSERT INTO agent_versions (id, agent_id, version_number, status, instructions, model, temperature, created_at_utc)
                SELECT id, id, 1, 'draft', instructions, 'unconfigured', 0.20, created_at_utc FROM agents;
                """);

            migrationBuilder.DropColumn(name: "instructions", table: "agents");

            migrationBuilder.CreateIndex(
                name: "ux_agents_live_name",
                table: "agents",
                column: "normalized_name",
                unique: true,
                filter: "deleted_at_utc IS NULL");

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

            migrationBuilder.CreateIndex(
                name: "ux_agent_versions_number",
                table: "agent_versions",
                columns: new[] { "agent_id", "version_number" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ux_agents_live_name",
                table: "agents");

            migrationBuilder.DropCheckConstraint(
                name: "ck_agents_role",
                table: "agents");

            migrationBuilder.DropCheckConstraint(
                name: "ck_agents_status",
                table: "agents");

            migrationBuilder.DropColumn(
                name: "normalized_name",
                table: "agents");

            migrationBuilder.DropColumn(
                name: "description",
                table: "agents");

            migrationBuilder.DropColumn(
                name: "status",
                table: "agents");

            migrationBuilder.AlterColumn<string>(
                name: "role",
                table: "agents",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<string>(
                name: "instructions",
                table: "agents",
                type: "character varying(12000)",
                maxLength: 12000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql("""
                UPDATE agents AS a SET instructions = COALESCE((
                    SELECT v.instructions FROM agent_versions AS v WHERE v.agent_id = a.id
                    ORDER BY (v.status = 'active') DESC, v.version_number DESC LIMIT 1), '');
                """);
            migrationBuilder.DropTable(name: "agent_versions");
        }
    }
}
