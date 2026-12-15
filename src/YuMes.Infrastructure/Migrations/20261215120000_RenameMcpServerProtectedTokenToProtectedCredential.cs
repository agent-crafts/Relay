using Microsoft.EntityFrameworkCore.Migrations;

namespace Relay.Infrastructure.Migrations;

public partial class RenameMcpServerProtectedTokenToProtectedCredential : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "protected_token",
            table: "mcp_servers",
            newName: "protected_credential");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "protected_credential",
            table: "mcp_servers",
            newName: "protected_token");
    }
}
