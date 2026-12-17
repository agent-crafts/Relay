using Microsoft.EntityFrameworkCore.Migrations;

namespace YuMes.Infrastructure.Migrations;

internal static class AddMcpServerIcon
{
    internal static void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "icon",
            table: "mcp_servers",
            type: "character varying(32)",
            maxLength: 32,
            nullable: false,
            defaultValue: "tool-mcp");
    }

    internal static void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "icon", table: "mcp_servers");
    }
}
