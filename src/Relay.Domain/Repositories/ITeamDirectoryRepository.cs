using Relay.Domain.Enums;

namespace Relay.Domain.Repositories;

public interface ITeamDirectoryRepository
{
    Task<TeamDirectoryResult> ListAsync(CancellationToken token);
}

public sealed record DepartmentSummary(Guid Id, string Name);
public sealed record TeamMemberSummary(Guid Id, string Name, string Icon, string JobTitle, string? Description,
    Guid AgentId, Guid DepartmentId, Guid? ReportsToId, TeamMemberStatus Status);
public sealed record TeamDirectoryResult(IReadOnlyList<DepartmentSummary> Departments, IReadOnlyList<TeamMemberSummary> Members);
