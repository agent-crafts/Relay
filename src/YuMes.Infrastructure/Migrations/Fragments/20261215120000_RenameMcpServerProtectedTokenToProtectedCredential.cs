using Microsoft.EntityFrameworkCore.Migrations;

namespace YuMes.Infrastructure.Migrations;

internal static class RenameMcpServerProtectedTokenToProtectedCredential
{
    internal static void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "protected_token",
            table: "mcp_servers",
            newName: "protected_credential");
    }

    internal static void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "protected_credential",
            table: "mcp_servers",
            newName: "protected_token");
    }
}
