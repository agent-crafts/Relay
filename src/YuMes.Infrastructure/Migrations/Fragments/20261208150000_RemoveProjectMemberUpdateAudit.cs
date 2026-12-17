using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YuMes.Infrastructure.Migrations
{
    internal static class RemoveProjectMemberUpdateAudit
    {
        internal static void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "updated_at_utc", table: "project_members");
            migrationBuilder.DropColumn(name: "updated_by", table: "project_members");
        }

        internal static void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(name: "updated_at_utc", table: "project_members", type: "timestamp with time zone", nullable: true);
            migrationBuilder.AddColumn<Guid>(name: "updated_by", table: "project_members", type: "uuid", nullable: true);
        }
    }
}
