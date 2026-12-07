using Relay.Domain.Entities;
using Relay.Domain.Repositories;

namespace Relay.Application.Projects.Commands;

public sealed record DeleteProjectCommand(Guid Id);

public sealed class DeleteProjectHandler(IProjectRepository projects)
{
    public Task<ProjectSaveResult> HandleAsync(DeleteProjectCommand command, CancellationToken token = default) =>
        projects.DeleteAsync(command.Id, token);
}
