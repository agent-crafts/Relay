using Relay.Application.Persistence;
using Relay.Domain.Entities;
using Relay.Domain.Repositories;

namespace Relay.Application.Projects.Commands;

public sealed record UpdateProjectCommand(Guid Id, string Name, string? Description, string? LogoUrl);

public sealed class UpdateProjectHandler(IProjectRepository projects, IUnitOfWork work)
{
    public Task<ProjectSaveResult> HandleAsync(UpdateProjectCommand command, CancellationToken token = default) =>
        work.ExecuteAsync(ct => projects.UpdateAsync(command.Id, command.Name, command.Description, command.LogoUrl, ct), ProjectSaveResult.Saved, failure => failure == PersistenceFailure.DuplicateProjectMembership ? ProjectSaveResult.AlreadyAssigned : ProjectSaveResult.Conflict, token);
}
