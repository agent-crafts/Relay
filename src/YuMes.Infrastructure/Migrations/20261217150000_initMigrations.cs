using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace YuMes.Infrastructure.Migrations;

public partial class InitMigrations : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "agents",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                role = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                instructions = table.Column<string>(type: "character varying(12000)", maxLength: 12000, nullable: false),
                deleted_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_agents", x => x.id);
            });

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

        migrationBuilder.CreateTable(
            name: "departments",
            columns: table => new
            {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table => table.PrimaryKey("pk_departments", x => x.id));

        migrationBuilder.CreateTable(
            name: "team_members",
            columns: table => new
            {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    icon = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    job_title = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    additional_instructions = table.Column<string>(type: "character varying(20000)", maxLength: 20000, nullable: true),
                    agent_id = table.Column<Guid>(type: "uuid", nullable: false),
                    department_id = table.Column<Guid>(type: "uuid", nullable: false),
                    reports_to_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status = table.Column<int>(type: "integer", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_team_members", x => x.id);
                table.CheckConstraint("ck_team_members_status", "status IN (0,1,2,3,4,5)");
                table.CheckConstraint("ck_team_members_reporting", "reports_to_id <> id");
                table.CheckConstraint("ck_team_members_inactive", "is_active OR status = 0");
                table.ForeignKey("FK_team_members_agents_agent_id", x => x.agent_id, "agents", "id", onDelete: ReferentialAction.Restrict);
                table.ForeignKey("FK_team_members_departments_department_id", x => x.department_id, "departments", "id", onDelete: ReferentialAction.Restrict);
                table.ForeignKey("FK_team_members_team_members_reports_to_id", x => x.reports_to_id, "team_members", "id", onDelete: ReferentialAction.Restrict);
            });
        migrationBuilder.CreateIndex("IX_team_members_agent_id", "team_members", "agent_id");
        migrationBuilder.CreateIndex("IX_team_members_department_id", "team_members", "department_id");
        migrationBuilder.CreateIndex("IX_team_members_reports_to_id", "team_members", "reports_to_id");

        migrationBuilder.CreateTable(
            name: "projects",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                logo_url = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: true),
                is_active = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table => table.PrimaryKey("pk_projects", x => x.id));

        migrationBuilder.CreateTable(
            name: "project_members",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                project_id = table.Column<Guid>(type: "uuid", nullable: false),
                user_id = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_project_members", x => x.id);
                table.ForeignKey("FK_project_members_projects_project_id", x => x.project_id, "projects", "id", onDelete: ReferentialAction.Restrict);
                table.ForeignKey("FK_project_members_users_user_id", x => x.user_id, "users", "id", onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex("IX_project_members_user_id", "project_members", "user_id");
        migrationBuilder.CreateIndex("ux_project_members_project_user", "project_members", new[] { "project_id", "user_id" }, unique: true);

        migrationBuilder.AddColumn<Guid>(name: "created_by", table: "agents", type: "uuid", nullable: true);
        migrationBuilder.AddColumn<Guid>(name: "updated_by", table: "agents", type: "uuid", nullable: true);
        migrationBuilder.AddColumn<Guid>(name: "created_by", table: "agent_versions", type: "uuid", nullable: true);
        migrationBuilder.AddColumn<Guid>(name: "updated_by", table: "agent_versions", type: "uuid", nullable: true);
        migrationBuilder.AddColumn<Guid>(name: "created_by", table: "departments", type: "uuid", nullable: true);
        migrationBuilder.AddColumn<Guid>(name: "updated_by", table: "departments", type: "uuid", nullable: true);
        migrationBuilder.AddColumn<Guid>(name: "created_by", table: "projects", type: "uuid", nullable: true);
        migrationBuilder.AddColumn<Guid>(name: "updated_by", table: "projects", type: "uuid", nullable: true);
        migrationBuilder.AddColumn<Guid>(name: "created_by", table: "project_members", type: "uuid", nullable: true);
        migrationBuilder.AddColumn<Guid>(name: "updated_by", table: "project_members", type: "uuid", nullable: true);
        migrationBuilder.AddColumn<Guid>(name: "created_by", table: "team_members", type: "uuid", nullable: true);
        migrationBuilder.AddColumn<Guid>(name: "updated_by", table: "team_members", type: "uuid", nullable: true);


        migrationBuilder.DropColumn(name: "updated_at_utc", table: "project_members");
        migrationBuilder.DropColumn(name: "updated_by", table: "project_members");

        migrationBuilder.AddColumn<Guid>(name: "project_id", table: "team_members", type: "uuid", nullable: true);
        migrationBuilder.CreateIndex(name: "IX_team_members_project_id", table: "team_members", column: "project_id");
        migrationBuilder.AddForeignKey(name: "FK_team_members_projects_project_id", table: "team_members", column: "project_id", principalTable: "projects", principalColumn: "id", onDelete: ReferentialAction.Restrict);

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

        migrationBuilder.AddColumn<string>(
                    name: "description", table: "departments",
                    type: "character varying(1000)", maxLength: 1000, nullable: true);
        migrationBuilder.DropColumn(name: "job_title", table: "team_members");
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
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("agent_tools");
        migrationBuilder.DropTable("tool_permissions");
        migrationBuilder.DropTable("project_members");
        migrationBuilder.DropTable("team_members");
        migrationBuilder.DropTable("projects");
        migrationBuilder.DropTable("departments");
        migrationBuilder.DropTable("agent_versions");
        migrationBuilder.DropTable("agents");
    }

}
