using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Relay.Domain.Entities;
using Relay.Domain.Repositories;
using Relay.Infrastructure;
using Relay.Infrastructure.Persistence;

namespace Relay.IntegrationTests.Repositories;

public sealed class PostgreSqlFactAttribute : FactAttribute
{
    public PostgreSqlFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("RELAY_TEST_POSTGRES")))
            Skip = "Set RELAY_TEST_POSTGRES to a migrated PostgreSQL test database.";
    }
}

public class GenericRepositoryTests
{
    [PostgreSqlFact]
    public async Task User_repository_stages_and_persists_changes_in_the_current_scope()
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:Relay"] = Environment.GetEnvironmentVariable("RELAY_TEST_POSTGRES")
        }).Build();
        await using var provider = new ServiceCollection().AddInfrastructure(configuration).BuildServiceProvider();
        await using var scope = provider.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<RelayDbContext>();
        var work = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        var repo = scope.ServiceProvider.GetRequiredService<IGenericRepository<User>>();
        await using var transaction = await db.Database.BeginTransactionAsync();
        var user = User.CreateMember(Guid.NewGuid().ToString("N"), "repository@example.org");

        repo.Add(user);
        Assert.False(await db.Users.AnyAsync(u => u.Id == user.Id));
        Assert.Equal(1, await work.SaveChangesAsync());
        db.ChangeTracker.Clear();
        var loaded = await repo.SingleOrDefaultAsync(u => u.GoogleSubject == user.GoogleSubject);
        Assert.NotNull(loaded);
        Assert.Equal(user.Id, loaded.Id);
        // Keep the original concurrency token tracked while changing the entity.
        loaded.Deactivate();
        repo.Update(loaded);
        await work.SaveChangesAsync();
        db.ChangeTracker.Clear();
        var saved = await repo.GetByIdAsync(user.Id);
        Assert.NotNull(saved);
        Assert.False(saved.IsActive);
        Assert.Single(await repo.ListAsync(take: 1));
        repo.Remove(saved);
        await work.SaveChangesAsync();
        Assert.Null(await repo.GetByIdAsync(user.Id));
        await transaction.RollbackAsync();
    }
}