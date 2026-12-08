using System.Linq.Expressions;
using Relay.Application.Users.Commands;
using Relay.Domain.Entities;
using Relay.Domain.Enums;
using Relay.Domain.Queries;
using Relay.Domain.Repositories;

namespace Relay.Application.Tests.Users;

public class ResolveGoogleUserTests
{
    [Fact]
    public async Task First_sign_in_creates_a_member_and_repeat_sign_in_does_not_write_again()
    {
        var users = new TestUsers();
        var handler = new ResolveGoogleUserHandler(users, users);
        var command = new ResolveGoogleUserCommand("abc", "new@example.org");
        var first = Assert.IsType<ResolveGoogleUserResult.Resolved>(await handler.HandleAsync(command));
        var next = Assert.IsType<ResolveGoogleUserResult.Resolved>(await handler.HandleAsync(command));
        Assert.True(first.WasCreated);
        Assert.Equal(UserRole.User, first.Role);
        Assert.Equal(first with { WasCreated = false }, next);
        Assert.Equal(1, users.Saves);
    }

    [Fact]
    public async Task Profile_sync_preserves_owner_identity_and_does_not_match_other_subjects_by_email()
    {
        var owner = User.CreateOwner("abc", "old@example.org");
        var users = new TestUsers(owner);
        var handler = new ResolveGoogleUserHandler(users, users);
        var command = new ResolveGoogleUserCommand("abc", "new@example.org", "Updated");
        var updated = Assert.IsType<ResolveGoogleUserResult.Resolved>(await handler.HandleAsync(command));
        Assert.Equal(new ResolveGoogleUserResult.Resolved(owner.Id, command.Email, "Updated", UserRole.Owner, false), updated);
        var other = Assert.IsType<ResolveGoogleUserResult.Resolved>(await handler.HandleAsync(command with { GoogleSubject = "ABC" }));
        Assert.NotEqual(owner.Id, other.UserId);
        Assert.Equal(UserRole.User, other.Role);
        Assert.Equal(2, users.Saves);
    }

    [Fact]
    public async Task Inactive_account_is_denied_without_profile_changes()
    {
        var member = User.CreateMember("abc", "old@example.org");
        member.Deactivate();
        var users = new TestUsers(member);
        var result = await new ResolveGoogleUserHandler(users, users).HandleAsync(new("abc", "new@example.org"));
        Assert.IsType<ResolveGoogleUserResult.Inactive>(result);
        Assert.Equal("old@example.org", member.Email);
        Assert.Equal(0, users.Saves);
    }

    private sealed class TestUsers(params User[] initial) : IUserRepository, IUnitOfWork
    {
        private readonly List<User> members = [..initial];
        public Task<TResult> ExecuteInTransactionAsync<TResult>(Func<CancellationToken, Task<TResult>> operation, Func<TResult, bool> succeeded, Func<PersistenceFailure, TResult> onFailure, CancellationToken token = default) => operation(token);
        public int Saves { get; private set; }
        public Task<bool> SetAccessAsync(Guid ownerId, Guid userId, UserRole role, bool active, CancellationToken token = default) => throw new NotSupportedException();
        public Task<PagedResult<User>> SearchAsync(UserDirectoryQuery query, CancellationToken token = default) => throw new NotSupportedException();
        public Task<User?> GetByGoogleSubjectAsync(string subject, CancellationToken cancellationToken = default) =>
            Task.FromResult(members.SingleOrDefault(u => u.GoogleSubject == subject));
        public void Add(User user) => members.Add(user);
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => Task.FromResult(++Saves);
        public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<User?> SingleOrDefaultAsync(Expression<Func<User, bool>> predicate, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<User>> ListAsync(int skip = 0, int take = 50, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public void Update(User entity) => throw new NotSupportedException();
        public void Remove(User entity) => throw new NotSupportedException();
    }
}