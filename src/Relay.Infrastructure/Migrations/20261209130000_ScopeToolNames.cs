using Microsoft.EntityFrameworkCore.Migrations;

namespace Relay.Infrastructure.Migrations;

public partial class ScopeToolNames : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex("ux_tools_name", "tools");
        migrationBuilder.DropColumn("normalized_name", "tools");
        migrationBuilder.Sql("""
            UPDATE tools AS t
            SET name = m.remote_name
            FROM mcp_tools AS m
            WHERE m.tool_id = t.id AND t.type = 1;
            """);
        migrationBuilder.CreateIndex("ux_tools_native_name", "tools", "name", unique: true, filter: "type = 0");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex("ux_tools_native_name", "tools");
        migrationBuilder.Sql("""
            UPDATE tools SET name = 'mcp_' || replace(id::text, '-', '') WHERE type = 1;
            """);
        migrationBuilder.AddColumn<string>("normalized_name", "tools", type: "text", nullable: true,
            computedColumnSql: "lower(name)", stored: true);
        migrationBuilder.CreateIndex("ux_tools_name", "tools", "normalized_name", unique: true);
    }
}
