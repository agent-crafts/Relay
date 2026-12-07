using Relay.Domain.Entities;
using Relay.Domain.Repositories;

namespace Relay.Application.Projects.Commands;

public sealed record RemoveProjectMemberCommand(Guid ProjectId, Guid UserId);

public sealed class RemoveProjectMemberHandler(IProjectRepository projects)
{
    public Task<ProjectSaveResult> HandleAsync(RemoveProjectMemberCommand command, CancellationToken token = default) =>
        projects.RemoveMemberAsync(command.ProjectId, command.UserId, token);
}
