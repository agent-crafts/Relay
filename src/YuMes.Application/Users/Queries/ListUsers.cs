using Relay.Domain.Enums;
using Relay.Domain.Queries;
using Relay.Domain.Repositories;

namespace Relay.Application.Users.Queries;

public sealed record UserSummary(Guid Id, string DisplayName, string Email, UserRole Role, bool IsActive, string? PictureUrl);
public sealed record UserPage(string Search, UserSort Sort, bool Descending, PagedResult<UserSummary> Results);

public sealed class ListUsersHandler(IUserRepository users)
{
    public const int PageSize = 10;

    public async Task<UserPage> HandleAsync(string search, UserSort sort, bool descending, int page, CancellationToken cancellationToken = default, Guid? unassignedToProjectId = null)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(page, 1);
        var term = search.Trim();
        var rows = await users.SearchAsync(new(term, sort, descending, page, PageSize, unassignedToProjectId), cancellationToken);
        return new(term, sort, descending, rows.Select(u => new UserSummary(u.Id, u.DisplayName, u.Email, u.Role, u.IsActive, u.PictureUrl)));
    }
}