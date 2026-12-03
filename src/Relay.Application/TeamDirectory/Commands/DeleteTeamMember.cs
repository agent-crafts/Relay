using Relay.Domain.Repositories;

namespace Relay.Application.TeamDirectory.Commands;

public sealed record DeleteTeamMemberCommand(Guid MemberId);

public sealed class DeleteTeamMemberHandler(ITeamDirectoryRepository directory)
{
    public Task<TeamMemberSaveResult> HandleAsync(DeleteTeamMemberCommand command, CancellationToken token = default) =>
        directory.DeleteMemberAsync(command.MemberId, token);
}
