using Microsoft.EntityFrameworkCore.Migrations;

namespace YuMes.Infrastructure.Migrations;

internal static class AddProjectManagerRole
{
    internal static void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropCheckConstraint("ck_users_role", "users");
        migrationBuilder.AddCheckConstraint("ck_users_role", "users", "role IN (0, 1, 2)");
    }

    internal static void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("UPDATE users SET role = 1 WHERE role = 2");
        migrationBuilder.DropCheckConstraint("ck_users_role", "users");
        migrationBuilder.AddCheckConstraint("ck_users_role", "users", "role IN (0, 1)");
    }
}
