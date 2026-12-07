using Relay.Domain.Extensions;
using Relay.Domain.Repositories;

namespace Relay.Application.TeamDirectory.Commands;

public sealed record DeleteTeamMemberCommand(Guid MemberId, string? ConfirmationName = null);

public sealed class DeleteTeamMemberHandler(ITeamDirectoryRepository directory, IUnitOfWork work)
{
    public Task<TeamMemberSaveResult> HandleAsync(DeleteTeamMemberCommand command, CancellationToken token = default) =>
        work.ExecuteAsync(async ct =>
        {
            var entity = await directory.GetByIdAsync(command.MemberId, ct);
            if (entity is null || !entity.IsActive) return TeamMemberSaveResult.NotFound;
            if (!string.Equals(entity.Name, command.ConfirmationName, StringComparison.Ordinal)) return TeamMemberSaveResult.ConfirmationMismatch;
            return await directory.DeleteAsync(command.MemberId, ct);
        }, TeamMemberSaveResult.Saved, _ => TeamMemberSaveResult.Conflict, token);
}
