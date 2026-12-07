using Relay.Application.Persistence;
using Relay.Domain.Repositories;

namespace Relay.Application.TeamDirectory.Commands;

public sealed record DeleteTeamMemberCommand(Guid MemberId);

public sealed class DeleteTeamMemberHandler(ITeamDirectoryRepository directory, IUnitOfWork work)
{
    public Task<TeamMemberSaveResult> HandleAsync(DeleteTeamMemberCommand command, CancellationToken token = default) =>
        work.ExecuteAsync(ct => directory.DeleteAsync(command.MemberId, ct), TeamMemberSaveResult.Saved, _ => TeamMemberSaveResult.Conflict, token);
}
