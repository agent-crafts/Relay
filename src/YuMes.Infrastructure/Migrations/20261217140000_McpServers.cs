using Microsoft.EntityFrameworkCore.Migrations;

namespace YuMes.Infrastructure.Migrations;

public partial class McpServers : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        CreateToolCatalog.Up(migrationBuilder);
        AddMcpTools.Up(migrationBuilder);
        AddMcpServerAuthentication.Up(migrationBuilder);
        RenameMcpServerProtectedTokenToProtectedCredential.Up(migrationBuilder);
        AddMcpServerIcon.Up(migrationBuilder);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        AddMcpServerIcon.Down(migrationBuilder);
        RenameMcpServerProtectedTokenToProtectedCredential.Down(migrationBuilder);
        AddMcpServerAuthentication.Down(migrationBuilder);
        AddMcpTools.Down(migrationBuilder);
        CreateToolCatalog.Down(migrationBuilder);
    }
}
