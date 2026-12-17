using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace YuMes.Infrastructure.Migrations;

public partial class InitUsers : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "users",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                google_subject = table.Column<string>(type: "text", nullable: false, collation: "C"),
                email = table.Column<string>(type: "text", nullable: false),
                display_name = table.Column<string>(type: "text", nullable: false),
                role = table.Column<int>(type: "integer", nullable: false),
                is_active = table.Column<bool>(type: "boolean", nullable: false),
                created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_users", x => x.id);
                table.CheckConstraint("ck_users_role", "role IN (0, 1)");
            });

        migrationBuilder.CreateIndex(
            name: "ux_users_google_subject",
            table: "users",
            column: "google_subject",
            unique: true);

        migrationBuilder.AddColumn<string>(
            name: "picture_url",
            table: "users",
            type: "text",
            nullable: true);

        migrationBuilder.DropCheckConstraint("ck_users_role", "users");
        migrationBuilder.AddCheckConstraint("ck_users_role", "users", "role IN (0, 1, 2)");

        migrationBuilder.AddColumn<Guid>(name: "created_by", table: "users", type: "uuid", nullable: true);
        migrationBuilder.AddColumn<Guid>(name: "updated_by", table: "users", type: "uuid", nullable: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "created_by", table: "users");
        migrationBuilder.DropColumn(name: "updated_by", table: "users");

        migrationBuilder.Sql("UPDATE users SET role = 1 WHERE role = 2");
        migrationBuilder.DropCheckConstraint("ck_users_role", "users");
        migrationBuilder.AddCheckConstraint("ck_users_role", "users", "role IN (0, 1)");

        migrationBuilder.DropColumn(
            name: "picture_url",
            table: "users");

        migrationBuilder.DropTable(
            name: "users");
    }
}
