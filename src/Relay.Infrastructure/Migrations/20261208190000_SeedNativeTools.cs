using Microsoft.EntityFrameworkCore.Migrations;

namespace Relay.Infrastructure.Migrations;

public partial class SeedNativeTools : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            INSERT INTO tools (id, name, display_name, description, type, status, created_at_utc)
            VALUES ('e5c726a3-83df-49f0-82c1-fd2f97a1b501', 'list_engineering_agents',
                'List Engineering Agents',
                'Lists configured Relay agents with their IDs, names, roles, descriptions and configuration status. Does not indicate duty or workload availability.',
                0, 0, TIMESTAMPTZ '2026-12-08 19:00:00+00')
            ON CONFLICT (normalized_name) DO NOTHING;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Preserve catalog records and administrative changes on rollback.
    }
}
