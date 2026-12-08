using Microsoft.EntityFrameworkCore.Migrations;
namespace Relay.Infrastructure.Migrations;
public partial class AddUserToolPermissions : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            CREATE TABLE tool_permissions (
                id uuid NOT NULL CONSTRAINT pk_tool_permissions PRIMARY KEY,
                tool_id uuid NOT NULL CONSTRAINT "FK_tool_permissions_tools_tool_id" REFERENCES tools(id) ON DELETE CASCADE,
                role integer NOT NULL CONSTRAINT ck_tool_permissions_user_role CHECK (role IN (0,1,2)),
                created_at_utc timestamptz NOT NULL,
                created_by uuid NULL,
                updated_at_utc timestamptz NULL,
                updated_by uuid NULL
            );
            CREATE UNIQUE INDEX ux_tool_permissions_tool_role ON tool_permissions(tool_id, role);
            """);
    }
    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.DropTable("tool_permissions");
}
