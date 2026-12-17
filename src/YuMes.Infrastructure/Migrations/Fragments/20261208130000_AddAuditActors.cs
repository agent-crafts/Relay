using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YuMes.Infrastructure.Migrations;

internal static class AddAuditActors
{
    internal static void UpUsers(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(name: "created_by", table: "users", type: "uuid", nullable: true);
        migrationBuilder.AddColumn<Guid>(name: "updated_by", table: "users", type: "uuid", nullable: true);
    }

    internal static void DownUsers(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "created_by", table: "users");
        migrationBuilder.DropColumn(name: "updated_by", table: "users");
    }

    internal static void UpRest(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(name: "created_by", table: "agents", type: "uuid", nullable: true);
        migrationBuilder.AddColumn<Guid>(name: "updated_by", table: "agents", type: "uuid", nullable: true);
        migrationBuilder.AddColumn<Guid>(name: "created_by", table: "agent_versions", type: "uuid", nullable: true);
        migrationBuilder.AddColumn<Guid>(name: "updated_by", table: "agent_versions", type: "uuid", nullable: true);
        migrationBuilder.AddColumn<Guid>(name: "created_by", table: "departments", type: "uuid", nullable: true);
        migrationBuilder.AddColumn<Guid>(name: "updated_by", table: "departments", type: "uuid", nullable: true);
        migrationBuilder.AddColumn<Guid>(name: "created_by", table: "projects", type: "uuid", nullable: true);
        migrationBuilder.AddColumn<Guid>(name: "updated_by", table: "projects", type: "uuid", nullable: true);
        migrationBuilder.AddColumn<Guid>(name: "created_by", table: "project_members", type: "uuid", nullable: true);
        migrationBuilder.AddColumn<Guid>(name: "updated_by", table: "project_members", type: "uuid", nullable: true);
        migrationBuilder.AddColumn<Guid>(name: "created_by", table: "team_members", type: "uuid", nullable: true);
        migrationBuilder.AddColumn<Guid>(name: "updated_by", table: "team_members", type: "uuid", nullable: true);
    }

    internal static void DownRest(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "created_by", table: "agents");
        migrationBuilder.DropColumn(name: "updated_by", table: "agents");
        migrationBuilder.DropColumn(name: "created_by", table: "agent_versions");
        migrationBuilder.DropColumn(name: "updated_by", table: "agent_versions");
        migrationBuilder.DropColumn(name: "created_by", table: "departments");
        migrationBuilder.DropColumn(name: "updated_by", table: "departments");
        migrationBuilder.DropColumn(name: "created_by", table: "projects");
        migrationBuilder.DropColumn(name: "updated_by", table: "projects");
        migrationBuilder.DropColumn(name: "created_by", table: "project_members");
        migrationBuilder.DropColumn(name: "updated_by", table: "project_members");
        migrationBuilder.DropColumn(name: "created_by", table: "team_members");
        migrationBuilder.DropColumn(name: "updated_by", table: "team_members");
    }
}
