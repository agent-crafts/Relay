using Microsoft.EntityFrameworkCore.Migrations;

namespace Relay.Infrastructure.Migrations;

public partial class RemoveToolPermissionUpdateAudit : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "updated_at_utc", table: "tool_permissions");
        migrationBuilder.DropColumn(name: "updated_by", table: "tool_permissions");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTimeOffset>(name: "updated_at_utc", table: "tool_permissions", type: "timestamp with time zone", nullable: true);
        migrationBuilder.AddColumn<Guid>(name: "updated_by", table: "tool_permissions", type: "uuid", nullable: true);
    }
}
