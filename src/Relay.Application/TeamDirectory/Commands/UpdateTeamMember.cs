using Relay.Domain.Entities;
using Relay.Domain.Repositories;

namespace Relay.Application.TeamDirectory.Commands;

public sealed record UpdateTeamMemberCommand(Guid MemberId, string Name, string Icon, string JobTitle,
    Guid AgentId, Guid DepartmentId, Guid? ReportsToId, string? Description, string? AdditionalInstructions);

public sealed class UpdateTeamMemberHandler(ITeamDirectoryRepository directory)
{
    public Task<TeamMemberSaveResult> HandleAsync(UpdateTeamMemberCommand command, CancellationToken token = default) =>
        directory.SaveMemberAsync(TeamMember.Create(command.Name, command.Icon, command.JobTitle,
            command.AgentId, command.DepartmentId, command.Description, command.AdditionalInstructions),
            command.MemberId, command.ReportsToId, token);
}
