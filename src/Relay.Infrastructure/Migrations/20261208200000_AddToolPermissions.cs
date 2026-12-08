using Microsoft.EntityFrameworkCore.Migrations;

namespace Relay.Infrastructure.Migrations;

public partial class AddToolPermissions : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable("tool_permissions", table => new
        {
            id = table.Column<Guid>(type: "uuid", nullable: false),
            tool_id = table.Column<Guid>(type: "uuid", nullable: false),
            role = table.Column<int>(type: "integer", nullable: false),
            created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
            created_by = table.Column<Guid>(type: "uuid", nullable: true),
            updated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
            updated_by = table.Column<Guid>(type: "uuid", nullable: true)
        }, constraints: table =>
        {
            table.PrimaryKey("pk_tool_permissions", x => x.id);
            table.ForeignKey("FK_tool_permissions_tools_tool_id", x => x.tool_id, "tools", "id", onDelete: ReferentialAction.Cascade);
            table.CheckConstraint("ck_tool_permissions_role", "role IN (0,1,2,3,4,5,6,7)");
        });
        migrationBuilder.CreateIndex("ux_tool_permissions_tool_role", "tool_permissions", new[] { "tool_id", "role" }, unique: true);
        migrationBuilder.Sql("""
            INSERT INTO tool_permissions (id, tool_id, role, created_at_utc)
            SELECT 'f01ac9b1-caa7-45e1-a9a4-349d83eae101', id, 0, CURRENT_TIMESTAMP
            FROM tools WHERE name = 'list_engineering_agents' AND type = 0 AND deleted_at_utc IS NULL;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.DropTable("tool_permissions");
}
