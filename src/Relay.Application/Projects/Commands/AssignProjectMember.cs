using Relay.Domain.Entities;
using Relay.Domain.Repositories;

namespace Relay.Application.Projects.Commands;

public sealed record AssignProjectMemberCommand(Guid ProjectId, Guid UserId);

public sealed class AssignProjectMemberHandler(IProjectRepository projects)
{
    public Task<ProjectSaveResult> HandleAsync(AssignProjectMemberCommand command, CancellationToken token = default) =>
        projects.AssignMemberAsync(command.ProjectId, command.UserId, token);
}
