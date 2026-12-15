using Relay.Domain.Entities;
using Relay.Domain.Enums;
using Relay.Domain.Queries;

namespace Relay.Domain.Repositories;

public interface IUserRepository : IGenericRepository<User>
{
    /// <summary>Find an account by its exact Google subject, including deactivated accounts.</summary>
    Task<User?> GetByGoogleSubjectAsync(string googleSubject, CancellationToken cancellationToken = default);
    Task<PagedResult<User>> SearchAsync(UserDirectoryQuery query, CancellationToken cancellationToken = default);
    Task<bool> SetAccessAsync(Guid ownerId, Guid userId, UserRole role, bool active, CancellationToken cancellationToken = default);
}

public enum UserSort { Account, Email, Role, Status }

public sealed record UserDirectoryQuery(string Search, UserSort Sort, bool Descending, int Page, int PageSize, Guid? UnassignedToProjectId = null);
