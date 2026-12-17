using Microsoft.EntityFrameworkCore.Migrations;

namespace YuMes.Infrastructure.Migrations;

public partial class AddMcpServerIcon : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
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
    }
}
