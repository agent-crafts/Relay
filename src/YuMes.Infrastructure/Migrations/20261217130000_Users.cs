using Microsoft.EntityFrameworkCore.Migrations;

namespace YuMes.Infrastructure.Migrations;

public partial class Users : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        InitialUsers.Up(migrationBuilder);
        AddUserPictureUrl.Up(migrationBuilder);
        AddProjectManagerRole.Up(migrationBuilder);
        AddAuditActors.UpUsers(migrationBuilder);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        AddAuditActors.DownUsers(migrationBuilder);
        AddProjectManagerRole.Down(migrationBuilder);
        AddUserPictureUrl.Down(migrationBuilder);
        InitialUsers.Down(migrationBuilder);
    }
}
