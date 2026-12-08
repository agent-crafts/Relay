using Relay.Domain.Extensions;
using Relay.Domain.Entities;
using Relay.Domain.Repositories;

namespace Relay.Application.Projects.Commands;

public sealed record DeleteProjectCommand(Guid Id, string? ConfirmationName = null);

public sealed class DeleteProjectHandler(IProjectRepository projects, IUnitOfWork work)
{
    public Task<ProjectSaveResult> HandleAsync(DeleteProjectCommand command, CancellationToken token = default) =>
        work.ExecuteAsync(async ct =>
        {
            var entity = await projects.GetByIdAsync(command.Id, ct);
            if (entity is null || !entity.IsActive) return ProjectSaveResult.NotFound;
            if (!string.Equals(entity.Name, command.ConfirmationName, StringComparison.Ordinal)) return ProjectSaveResult.ConfirmationMismatch;
            return await projects.DeleteAsync(command.Id, ct);
        }, ProjectSaveResult.Saved, failure => failure == PersistenceFailure.DuplicateProjectMembership ? ProjectSaveResult.AlreadyAssigned : ProjectSaveResult.Conflict, token);
}
