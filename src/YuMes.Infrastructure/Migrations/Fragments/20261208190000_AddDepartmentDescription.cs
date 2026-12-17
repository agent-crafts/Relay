using Microsoft.EntityFrameworkCore.Migrations;

namespace YuMes.Infrastructure.Migrations;

internal static class AddDepartmentDescription
{
    internal static void Up(MigrationBuilder migrationBuilder) =>
        migrationBuilder.AddColumn<string>(
            name: "description", table: "departments",
            type: "character varying(1000)", maxLength: 1000, nullable: true);

    internal static void Down(MigrationBuilder migrationBuilder) =>
        migrationBuilder.DropColumn(name: "description", table: "departments");
}
