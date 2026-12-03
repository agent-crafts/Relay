using Relay.Domain.Repositories;

namespace Relay.Application.TeamDirectory.Queries;

public sealed class ListTeamDirectoryHandler(ITeamDirectoryRepository directory)
{
    public Task<TeamDirectorySnapshot> HandleAsync(CancellationToken token = default) => directory.ListAsync(token);
}
