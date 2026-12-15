using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Relay.Infrastructure.Migrations
{
    public partial class RemoveProjectMemberUpdateAudit : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "updated_at_utc", table: "project_members");
            migrationBuilder.DropColumn(name: "updated_by", table: "project_members");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(name: "updated_at_utc", table: "project_members", type: "timestamp with time zone", nullable: true);
            migrationBuilder.AddColumn<Guid>(name: "updated_by", table: "project_members", type: "uuid", nullable: true);
        }
    }
}
