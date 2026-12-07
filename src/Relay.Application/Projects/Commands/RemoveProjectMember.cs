using Relay.Application.Persistence;
using Relay.Domain.Entities;
using Relay.Domain.Repositories;

namespace Relay.Application.Projects.Commands;

public sealed record RemoveProjectMemberCommand(Guid ProjectId, Guid UserId);

public sealed class RemoveProjectMemberHandler(IProjectRepository projects, IUnitOfWork work)
{
    public Task<ProjectSaveResult> HandleAsync(RemoveProjectMemberCommand command, CancellationToken token = default) =>
        work.ExecuteAsync(ct => projects.RemoveMemberAsync(command.ProjectId, command.UserId, ct), ProjectSaveResult.Saved, failure => failure == PersistenceFailure.DuplicateProjectMembership ? ProjectSaveResult.AlreadyAssigned : ProjectSaveResult.Conflict, token);
}
