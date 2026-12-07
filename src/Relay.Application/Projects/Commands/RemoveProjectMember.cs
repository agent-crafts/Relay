using Relay.Domain.Extensions;
using Relay.Domain.Entities;
using Relay.Domain.Repositories;

namespace Relay.Application.Projects.Commands;

public sealed record RemoveProjectMemberCommand(Guid ProjectId, Guid UserId, string? ConfirmationName = null);

public sealed class RemoveProjectMemberHandler(IProjectRepository projects, IUnitOfWork work)
{
    public Task<ProjectSaveResult> HandleAsync(RemoveProjectMemberCommand command, CancellationToken token = default) =>
        work.ExecuteAsync(async ct =>
        {
            var project = await projects.GetByIdAsync(command.ProjectId, ct);
            if (project is null || !project.IsActive) return ProjectSaveResult.NotFound;
            var members = await projects.ListMembersAsync(command.ProjectId, ct);
            var member = members.SingleOrDefault(m => m.UserId == command.UserId);
            if (member is null) return ProjectSaveResult.NotAssigned;
            if (!string.Equals(member.DisplayName, command.ConfirmationName, StringComparison.Ordinal))
                return ProjectSaveResult.ConfirmationMismatch;
            return await projects.RemoveMemberAsync(command.ProjectId, command.UserId, ct);
        }, ProjectSaveResult.Saved, failure => failure == PersistenceFailure.DuplicateProjectMembership ? ProjectSaveResult.AlreadyAssigned : ProjectSaveResult.Conflict, token);
}
