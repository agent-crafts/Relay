using Relay.Domain.Entities;

namespace Relay.Domain.Repositories;

public interface IProjectRepository : IGenericRepository<Project>
{
    Task<IReadOnlyList<ProjectSummary>> ListAsync(CancellationToken token);
    Task<IReadOnlyList<ProjectSummary>> ListAssignedAsync(Guid userId, CancellationToken token);
    Task<Project?> GetAsync(Guid id, CancellationToken token);
    Task<ProjectSaveResult> CreateAsync(Project project, CancellationToken token);
    Task<ProjectSaveResult> UpdateAsync(Guid id, string name, string? description, string? logoUrl, CancellationToken token);
    Task<ProjectSaveResult> DeleteAsync(Guid id, CancellationToken token);
    Task<IReadOnlyList<ProjectMemberSummary>> ListMembersAsync(Guid projectId, CancellationToken token);
    Task<bool> IsAssignedAsync(Guid projectId, Guid userId, CancellationToken token);
    Task<ProjectSaveResult> AssignMemberAsync(Guid projectId, Guid userId, CancellationToken token);
    Task<ProjectSaveResult> RemoveMemberAsync(Guid projectId, Guid userId, CancellationToken token);
}

public sealed record ProjectSummary(Guid Id, string Name, string? Description, string? LogoUrl);
public sealed record ProjectMemberSummary(Guid UserId, string DisplayName, string Email);

public enum ProjectSaveResult
{
    Saved,
    NotFound,
    DuplicateName,
    Conflict,
    UserNotFound,
    InactiveUser,
    AlreadyAssigned,
    NotAssigned
}
