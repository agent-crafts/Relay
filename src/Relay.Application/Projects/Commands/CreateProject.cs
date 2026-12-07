using Relay.Application.Persistence;
using Relay.Domain.Entities;
using Relay.Domain.Repositories;

namespace Relay.Application.Projects.Commands;

public sealed record CreateProjectCommand(string Name, string? Description, string? LogoUrl);

public sealed class CreateProjectHandler(IProjectRepository projects, IUnitOfWork work)
{
    public Task<ProjectSaveResult> HandleAsync(CreateProjectCommand command, CancellationToken token = default) =>
        work.ExecuteAsync(ct => projects.CreateAsync(Project.Create(command.Name, command.Description, command.LogoUrl), ct), ProjectSaveResult.Saved, failure => failure == PersistenceFailure.DuplicateProjectMembership ? ProjectSaveResult.AlreadyAssigned : ProjectSaveResult.Conflict, token);
}
