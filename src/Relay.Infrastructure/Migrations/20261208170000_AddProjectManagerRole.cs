using Microsoft.EntityFrameworkCore.Migrations;

namespace Relay.Infrastructure.Migrations;

public partial class AddProjectManagerRole : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropCheckConstraint("ck_users_role", "users");
        migrationBuilder.AddCheckConstraint("ck_users_role", "users", "role IN (0, 1, 2)");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("UPDATE users SET role = 1 WHERE role = 2");
        migrationBuilder.DropCheckConstraint("ck_users_role", "users");
        migrationBuilder.AddCheckConstraint("ck_users_role", "users", "role IN (0, 1)");
    }
}
