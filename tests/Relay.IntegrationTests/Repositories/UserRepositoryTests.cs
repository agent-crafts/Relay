using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Relay.Domain.Entities;
using Relay.Domain.Enums;
using Relay.Domain.Repositories;
using Relay.Infrastructure;
using Relay.Infrastructure.Persistence;

namespace Relay.IntegrationTests.Repositories;

public class UserRepositoryTests
{
    [PostgreSqlFact]
    public async Task Access_updates_require_another_active_owner()
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        { ["ConnectionStrings:Relay"] = Environment.GetEnvironmentVariable("RELAY_TEST_POSTGRES") }).Build();
        await using var provider = new ServiceCollection().AddInfrastructure(config).BuildServiceProvider();
        await using var scope = provider.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<RelayDbContext>();
        var users = scope.ServiceProvider.GetRequiredService<IUserRepository>();
        await using var transaction = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        var owner = User.CreateOwner(Guid.NewGuid().ToString(), "owner@example.test");
        var member = User.CreateMember(Guid.NewGuid().ToString(), "member@example.test");
        db.Users.AddRange(owner, member);
        await db.SaveChangesAsync();

        Assert.False(await users.SetAccessAsync(owner.Id, owner.Id, UserRole.User, true));
        Assert.False(await users.SetAccessAsync(member.Id, owner.Id, UserRole.User, true));
        Assert.False(await users.SetAccessAsync(owner.Id, member.Id, UserRole.Owner, false));
        Assert.True(await users.SetAccessAsync(owner.Id, member.Id, UserRole.Owner, true));
        Assert.True(await users.SetAccessAsync(member.Id, owner.Id, UserRole.User, false));
        Assert.False(await users.SetAccessAsync(owner.Id, member.Id, UserRole.User, false));
        db.ChangeTracker.Clear();
        var saved = await users.GetByIdAsync(owner.Id);
        Assert.NotNull(saved);
        Assert.Equal(UserRole.User, saved.Role);
        Assert.False(saved.IsActive);
        await transaction.RollbackAsync();
    }

    [PostgreSqlFact]
    public async Task Concurrent_demotions_leave_one_active_owner()
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        { ["ConnectionStrings:Relay"] = Environment.GetEnvironmentVariable("RELAY_TEST_POSTGRES") }).Build();
        await using var provider = new ServiceCollection().AddInfrastructure(config).BuildServiceProvider();
        await using var scope = provider.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<RelayDbContext>();
        var first = User.CreateOwner(Guid.NewGuid().ToString(), "first@example.test");
        var second = User.CreateOwner(Guid.NewGuid().ToString(), "second@example.test");
        db.Users.AddRange(first, second);
        await db.SaveChangesAsync();
        var pair = db.Users.Where(u => u.Id == first.Id || u.Id == second.Id);
        try
        {
            async Task<bool> Demote(Guid actor, Guid target)
            {
                await using var request = provider.CreateAsyncScope();
                var repo = request.ServiceProvider.GetRequiredService<IUserRepository>();
                var work = request.ServiceProvider.GetRequiredService<IUnitOfWork>();
                return await work.ExecuteInTransactionAsync(ct => repo.SetAccessAsync(actor, target, UserRole.User, false, ct), saved => saved, _ => false);
            }

            Assert.Single((await Task.WhenAll(Demote(first.Id, second.Id), Demote(second.Id, first.Id))).Where(saved => saved));
            Assert.Equal(1, await pair.CountAsync(u => u.Role == UserRole.Owner && u.IsActive));
        }
        finally { await pair.ExecuteDeleteAsync(); }
    }

    [PostgreSqlFact]
    public async Task Grid_filters_literal_text_and_sorts_before_paging()
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        { ["ConnectionStrings:Relay"] = Environment.GetEnvironmentVariable("RELAY_TEST_POSTGRES") }).Build();
        await using var provider = new ServiceCollection().AddInfrastructure(config).BuildServiceProvider();
        await using var scope = provider.CreateAsyncScope();
        var scopedDb = scope.ServiceProvider.GetRequiredService<RelayDbContext>();
        await using var scopedTransaction = await scopedDb.Database.BeginTransactionAsync();
        var users = scope.ServiceProvider.GetRequiredService<IUserRepository>();
        var key = Guid.NewGuid().ToString("N");
        users.Add(User.CreateOwner(key+"a", $"a@{key}.test", key + " Alpha%"));
        var inactive = User.CreateMember(key+"b", $"b@{key}.test", key + " Beta_");
        inactive.Deactivate();
        users.Add(inactive);
        users.Add(User.CreateMember(key+"c", $"c@{key}.test", key + " Alphabet"));
        await scope.ServiceProvider.GetRequiredService<IUnitOfWork>().SaveChangesAsync();
        var page = await users.SearchAsync(new(key.ToUpperInvariant(), UserSort.Account, true, 2, 1));
        Assert.Equal(3, page.Pagination.Total);
        Assert.Equal(key+"c", Assert.Single(page.Items).GoogleSubject);
        var last = await users.SearchAsync(new(key, UserSort.Email, false, int.MaxValue, 2));
        Assert.Equal(2, last.Pagination.Page);
        Assert.Equal(key+"c", Assert.Single(last.Items).GoogleSubject);
        var byRole = await users.SearchAsync(new(key, UserSort.Role, false, 1, 1));
        Assert.Equal(key+"a", Assert.Single(byRole.Items).GoogleSubject);
        var byStatus = await users.SearchAsync(new(key, UserSort.Status, true, 1, 1));
        Assert.False(Assert.Single(byStatus.Items).IsActive);
        var literal = await users.SearchAsync(new(key + " Alpha%", UserSort.Account, false, 1, 5));
        Assert.Equal(1, literal.Pagination.Total);
        Assert.Equal(key+"a", Assert.Single(literal.Items).GoogleSubject);

        async Task<string[]> MatchingFixtures(string search)
        {
            var results = await users.SearchAsync(new(search, UserSort.Email, false, 1, int.MaxValue));
            return results.Items.Select(u => u.GoogleSubject).Where(s => s.StartsWith(key, StringComparison.Ordinal)).ToArray();
        }

        Assert.Equal(new[] { key + "a" }, await MatchingFixtures("OWNER"));
        Assert.Equal(new[] { key + "b", key + "c" }, await MatchingFixtures("user"));
        Assert.Equal(new[] { key + "a", key + "c" }, await MatchingFixtures("active"));
        Assert.Equal(new[] { key + "b" }, await MatchingFixtures("INACTIVE"));
    }

    [PostgreSqlFact]
    public async Task Subject_lookup_distinguishes_accounts_even_when_the_email_matches_and_returns_inactive_users()
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:Relay"] = Environment.GetEnvironmentVariable("RELAY_TEST_POSTGRES")
        }).Build();
        await using var provider = new ServiceCollection().AddInfrastructure(configuration).BuildServiceProvider();
        await using var scope = provider.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<RelayDbContext>();
        var users = scope.ServiceProvider.GetRequiredService<IUserRepository>();
        await using var transaction = await db.Database.BeginTransactionAsync();
        var subject = $"test-{Guid.NewGuid():N}";
        var member = User.CreateMember(subject, "shared@example.org");
        var other = User.CreateMember(subject.ToUpperInvariant(), member.Email);
        member.Deactivate();
        users.Add(member);
        users.Add(other);
        await scope.ServiceProvider.GetRequiredService<IUnitOfWork>().SaveChangesAsync();
        db.ChangeTracker.Clear();

        var found = await users.GetByGoogleSubjectAsync(subject);
        Assert.NotNull(found);
        Assert.Equal(member.Id, found.Id);
        Assert.False(found.IsActive);
        Assert.Equal(other.Id, (await users.GetByGoogleSubjectAsync(other.GoogleSubject))?.Id);
        Assert.Null(await users.GetByGoogleSubjectAsync(subject + "-missing"));
        await transaction.RollbackAsync();
    }
}