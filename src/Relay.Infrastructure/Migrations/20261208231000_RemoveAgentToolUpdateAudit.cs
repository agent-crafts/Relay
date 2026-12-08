using Microsoft.EntityFrameworkCore.Migrations;

namespace Relay.Infrastructure.Migrations;

public partial class RemoveAgentToolUpdateAudit : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "updated_at_utc", table: "agent_tools");
        migrationBuilder.DropColumn(name: "updated_by", table: "agent_tools");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTimeOffset>(name: "updated_at_utc", table: "agent_tools", type: "timestamp with time zone", nullable: true);
        migrationBuilder.AddColumn<Guid>(name: "updated_by", table: "agent_tools", type: "uuid", nullable: true);
    }
}
