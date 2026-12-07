using Relay.Domain.Entities;
using Relay.Domain.Repositories;

namespace Relay.Application.Projects.Commands;

public sealed record UpdateProjectCommand(Guid Id, string Name, string? Description, string? LogoUrl);

public sealed class UpdateProjectHandler(IProjectRepository projects)
{
    public Task<ProjectSaveResult> HandleAsync(UpdateProjectCommand command, CancellationToken token = default) =>
        projects.UpdateAsync(command.Id, command.Name, command.Description, command.LogoUrl, token);
}
