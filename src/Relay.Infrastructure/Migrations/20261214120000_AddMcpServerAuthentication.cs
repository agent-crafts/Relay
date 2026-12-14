using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Relay.Infrastructure.Migrations
{
    public partial class AddMcpServerAuthentication : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "authentication_type", table: "mcp_servers");
            migrationBuilder.DropColumn(name: "protected_token", table: "mcp_servers");
            migrationBuilder.DropColumn(name: "expires_at_utc", table: "mcp_servers");
        }
    }
}
