using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using YuMes.Infrastructure;
using YuMes.Infrastructure.Migrations;
using YuMes.Infrastructure.Persistence;

namespace YuMes.IntegrationTests.Repositories;

public class AgentRoleMigrationTests
{
    [PostgreSqlFact]
    public async Task Legacy_roles_are_consolidated_and_database_role_constraint_is_removed()
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:YuMes"] = Environment.GetEnvironmentVariable("YUMES_TEST_POSTGRES")
        }).Build();
        await using var provider = new ServiceCollection().AddInfrastructure(configuration).BuildServiceProvider();
        await using var scope = provider.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<YuMesDbContext>();
        await using var transaction = await db.Database.BeginTransactionAsync();

        // A session-local table shadows the real agents table. The actual migration
        // operations run against legacy fixtures without modifying the workspace data.
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TEMP TABLE agents (
                id integer PRIMARY KEY,
                role integer NOT NULL,
                deleted_at_utc timestamp with time zone,
                CONSTRAINT ck_agents_role CHECK (role IN (0,1,2,3,4,5,6,7))
            ) ON COMMIT DROP;
            INSERT INTO pg_temp.agents (id, role, deleted_at_utc)
            SELECT n, n, CASE WHEN n = 7 THEN CURRENT_TIMESTAMP ELSE NULL END
            FROM generate_series(0, 7) AS n;
            """);

        Assert.True(Assert.Single(await db.Database.SqlQueryRaw<bool>(
            "SELECT to_regclass('agents') = to_regclass('pg_temp.agents') AS \"Value\"").ToListAsync()));

        var generator = db.GetService<IMigrationsSqlGenerator>();
        var migrationsAssembly = db.GetService<IMigrationsAssembly>();
        Assert.Equal(
            new[]
            {
                "20261217130000_initUsers",
                "20261217135000_initTools",
                "20261217140000_initMcpServers",
                "20261217150000_initMigrations"
            },
            migrationsAssembly.Migrations.Keys.OrderBy(id => id, StringComparer.Ordinal));
        var migration = migrationsAssembly.CreateMigration(
            migrationsAssembly.Migrations["20261217150000_initMigrations"],
            db.Database.ProviderName!);
        var roleOperations = new MigrationOperation[]
        {
            migration.UpOperations
                .OfType<DropCheckConstraintOperation>()
                .Last(operation => operation.Name == "ck_agents_role"),
            migration.UpOperations
                .OfType<SqlOperation>()
                .Single(operation =>
                    operation.Sql.Contains("SET role = CASE role", StringComparison.Ordinal)
                    && operation.Sql.Contains("WHERE role BETWEEN 0 AND 7", StringComparison.Ordinal))
        };
        foreach (var command in generator.Generate(roleOperations))
            await db.Database.ExecuteSqlRawAsync(command.CommandText);

        Assert.Equal(new[] { 10, 10, 11, 13, 8, 8, 12, 8 },
            await db.Database.SqlQueryRaw<int>(
                "SELECT role AS \"Value\" FROM pg_temp.agents ORDER BY id").ToListAsync());
        Assert.Equal(new[] { 0, 1, 2, 3, 4, 5, 6, 7 },
            await db.Database.SqlQueryRaw<int>(
                "SELECT id AS \"Value\" FROM pg_temp.agents ORDER BY id").ToListAsync());
        Assert.Equal(7, Assert.Single(await db.Database.SqlQueryRaw<int>(
            "SELECT id AS \"Value\" FROM pg_temp.agents WHERE deleted_at_utc IS NOT NULL").ToListAsync()));

        await db.Database.ExecuteSqlRawAsync(
            "INSERT INTO pg_temp.agents (id, role) SELECT n, n FROM generate_series(8, 13) AS n");
        Assert.False(Assert.Single(await db.Database.SqlQueryRaw<bool>(
            """
            SELECT EXISTS (
                SELECT 1 FROM pg_constraint
                WHERE conrelid = 'pg_temp.agents'::regclass AND conname = 'ck_agents_role'
            ) AS "Value"
            """).ToListAsync()));

        // The database no longer restricts role IDs; Agent.Create/Update validate them in the domain.
        await db.Database.ExecuteSqlRawAsync("INSERT INTO pg_temp.agents (id, role) VALUES (100, 7)");
        Assert.Equal(7, Assert.Single(await db.Database.SqlQueryRaw<int>(
            "SELECT role AS \"Value\" FROM pg_temp.agents WHERE id = 100").ToListAsync()));

        await transaction.RollbackAsync();
    }
}
