using Relay.Domain.Entities;
using Relay.Domain.Repositories;

namespace Relay.Application.Projects.Commands;

public sealed record CreateProjectCommand(string Name, string? Description, string? LogoUrl);

public sealed class CreateProjectHandler(IProjectRepository projects)
{
    public Task<ProjectSaveResult> HandleAsync(CreateProjectCommand command, CancellationToken token = default) =>
        projects.CreateAsync(Project.Create(command.Name, command.Description, command.LogoUrl), token);
}
