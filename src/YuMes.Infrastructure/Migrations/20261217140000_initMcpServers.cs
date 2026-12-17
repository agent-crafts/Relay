using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace YuMes.Infrastructure.Migrations;

public partial class InitMcpServers : Migration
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

migrationBuilder.DropIndex("ux_tools_name", "tools");
migrationBuilder.DropColumn("normalized_name", "tools");
migrationBuilder.CreateIndex("ux_tools_native_name", "tools", "name", unique: true, filter: "type = 0");

migrationBuilder.AddColumn<string>("input_schema", "tools", type: "jsonb", nullable: true);
migrationBuilder.AddCheckConstraint("ck_tools_mcp_schema", "tools", "type <> 1 OR input_schema IS NOT NULL");

migrationBuilder.CreateTable(
    name: "mcp_servers",
    columns: table => new
    {
        id = table.Column<Guid>(type: "uuid", nullable: false),
        name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
        endpoint = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: false),
        is_enabled = table.Column<bool>(type: "boolean", nullable: false),
        created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
        updated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
        created_by = table.Column<Guid>(type: "uuid", nullable: true),
        updated_by = table.Column<Guid>(type: "uuid", nullable: true)
    },
    constraints: table => table.PrimaryKey("pk_mcp_servers", x => x.id));

migrationBuilder.CreateTable(
    name: "mcp_tools",
    columns: table => new
    {
        id = table.Column<Guid>(type: "uuid", nullable: false),
        tool_id = table.Column<Guid>(type: "uuid", nullable: false),
        mcp_server_id = table.Column<Guid>(type: "uuid", nullable: false),
        remote_name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
        created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
        updated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
        created_by = table.Column<Guid>(type: "uuid", nullable: true),
        updated_by = table.Column<Guid>(type: "uuid", nullable: true)
    },
    constraints: table =>
    {
        table.PrimaryKey("pk_mcp_tools", x => x.id);
        table.ForeignKey("FK_mcp_tools_tools_tool_id", x => x.tool_id, "tools", "id", onDelete: ReferentialAction.Cascade);
        table.ForeignKey("FK_mcp_tools_mcp_servers_mcp_server_id", x => x.mcp_server_id, "mcp_servers", "id", onDelete: ReferentialAction.Restrict);
    });

migrationBuilder.CreateIndex("ux_mcp_tools_tool_id", "mcp_tools", "tool_id", unique: true);
migrationBuilder.CreateIndex("ux_mcp_tools_server_remote_name", "mcp_tools", new[] { "mcp_server_id", "remote_name" }, unique: true);

    migrationBuilder.AddColumn<int>(
        name: "authentication_type",
        table: "mcp_servers",
        type: "integer",
        nullable: false,
        defaultValue: 0);

    migrationBuilder.AddColumn<string>(
        name: "protected_token",
        table: "mcp_servers",
        type: "text",
        nullable: true);

    migrationBuilder.AddColumn<DateTimeOffset>(
        name: "expires_at_utc",
        table: "mcp_servers",
        type: "timestamp with time zone",
        nullable: true);

migrationBuilder.RenameColumn(
    name: "protected_token",
    table: "mcp_servers",
    newName: "protected_credential");

migrationBuilder.AddColumn<string>(
    name: "icon",
    table: "mcp_servers",
    type: "character varying(32)",
    maxLength: 32,
    nullable: false,
    defaultValue: "tool-mcp");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "icon", table: "mcp_servers");

        migrationBuilder.RenameColumn(
            name: "protected_credential",
            table: "mcp_servers",
            newName: "protected_token");

        migrationBuilder.DropColumn(name: "authentication_type", table: "mcp_servers");
        migrationBuilder.DropColumn(name: "protected_token", table: "mcp_servers");
        migrationBuilder.DropColumn(name: "expires_at_utc", table: "mcp_servers");

        migrationBuilder.DropTable("mcp_tools");
        migrationBuilder.DropTable("mcp_servers");
        migrationBuilder.DropCheckConstraint("ck_tools_mcp_schema", "tools");
        migrationBuilder.DropColumn("input_schema", "tools");

        migrationBuilder.DropIndex("ux_tools_native_name", "tools");
        migrationBuilder.Sql("""
            UPDATE tools SET name = 'mcp_' || replace(id::text, '-', '') WHERE type = 1;
            """);
        migrationBuilder.AddColumn<string>("normalized_name", "tools", type: "text", nullable: true,
            computedColumnSql: "lower(name)", stored: true);
        migrationBuilder.CreateIndex("ux_tools_name", "tools", "normalized_name", unique: true);

        migrationBuilder.DropTable("tools");
    }
}
