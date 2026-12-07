using Relay.Application.Persistence;
using Relay.Domain.Entities;
using Relay.Domain.Repositories;

namespace Relay.Application.TeamDirectory.Commands;

public sealed record UpdateTeamMemberCommand(Guid MemberId, string Name, string Icon, string JobTitle,
    Guid AgentId, Guid DepartmentId, Guid? ReportsToId, string? Description, string? AdditionalInstructions);

public sealed class UpdateTeamMemberHandler(ITeamDirectoryRepository directory, IUnitOfWork work)
{
    public Task<TeamMemberSaveResult> HandleAsync(UpdateTeamMemberCommand command, CancellationToken token = default) =>
        work.ExecuteAsync(ct => directory.UpdateAsync(command.MemberId, TeamMember.Create(command.Name, command.Icon, command.JobTitle,
            command.AgentId, command.DepartmentId, command.Description, command.AdditionalInstructions),
            command.ReportsToId, ct), TeamMemberSaveResult.Saved, _ => TeamMemberSaveResult.Conflict, token);
}
