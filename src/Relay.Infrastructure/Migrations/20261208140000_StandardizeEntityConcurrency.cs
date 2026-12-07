using Microsoft.EntityFrameworkCore.Migrations;

namespace Relay.Infrastructure.Migrations;

public partial class StandardizeEntityConcurrency : Migration
{
    // Concurrency tokens are EF model metadata; no database schema changes.
    protected override void Up(MigrationBuilder migrationBuilder) { }
    protected override void Down(MigrationBuilder migrationBuilder) { }
}
