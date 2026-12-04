using Relay.Domain.Repositories;

namespace Relay.Application.TeamDirectory.Queries;

public sealed class ListTeamDirectoryHandler(ITeamDirectoryRepository directory)
{
    public Task<TeamDirectoryResult> HandleAsync(CancellationToken token = default) => directory.ListAsync(token);
    public Task<string?> GetAdditionalInstructionsAsync(Guid id, CancellationToken token = default) => directory.GetAdditionalInstructionsAsync(id, token);
}
