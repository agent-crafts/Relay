using Relay.Domain.Enums;
using Relay.Domain.Entities;

namespace Relay.Domain.Repositories;

public interface ITeamDirectoryRepository
{
    Task<string?> GetAdditionalInstructionsAsync(Guid id, CancellationToken token);
    Task<TeamDirectoryResult> ListAsync(CancellationToken token);
    Task<DepartmentSaveResult> SaveDepartmentAsync(Department department, Guid? existingId, CancellationToken token);
    Task<DepartmentSaveResult> DeleteDepartmentAsync(Guid id, CancellationToken token);
    Task<TeamMemberSaveResult> SaveMemberAsync(TeamMember member, Guid? existingId, Guid? reportsToId, CancellationToken token);
    Task<TeamMemberSaveResult> DeleteMemberAsync(Guid id, CancellationToken token);
}

public sealed record DepartmentSummary(Guid Id, string Name);
public sealed record TeamMemberSummary(Guid Id, string Name, string Icon, string JobTitle, string? Description,
    Guid AgentId, Guid DepartmentId, Guid? ReportsToId, TeamMemberStatus Status);
public sealed record TeamDirectoryResult(IReadOnlyList<DepartmentSummary> Departments, IReadOnlyList<TeamMemberSummary> Members);

public enum TeamMemberSaveResult { Saved, NotFound, InvalidAgent, InvalidDepartment, InvalidReportingLine, HasReports, Conflict }

public enum DepartmentSaveResult { Saved, NotFound, HasMembers, Conflict }
