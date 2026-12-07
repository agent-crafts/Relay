using Relay.Application.Persistence;
using Relay.Domain.Entities;
using Relay.Domain.Repositories;

namespace Relay.Application.TeamDirectory.Commands;

public sealed record CreateTeamMemberCommand(string Name, string Icon, string JobTitle,
    Guid AgentId, Guid DepartmentId, Guid? ReportsToId, string? Description, string? AdditionalInstructions);

public sealed class CreateTeamMemberHandler(ITeamDirectoryRepository directory, IUnitOfWork work)
{
    public Task<TeamMemberSaveResult> HandleAsync(CreateTeamMemberCommand command, CancellationToken token = default) =>
        work.ExecuteAsync(ct => directory.CreateAsync(TeamMember.Create(command.Name, command.Icon, command.JobTitle,
            command.AgentId, command.DepartmentId, command.Description, command.AdditionalInstructions),
            command.ReportsToId, ct), TeamMemberSaveResult.Saved, _ => TeamMemberSaveResult.Conflict, token);
}
