using Relay.Domain.Repositories;

namespace Relay.Application.Agents.Queries;

public sealed class ListAgentsHandler(IAgentRepository agents)
{
    public Task<IReadOnlyList<AgentSummary>> HandleAsync(CancellationToken token = default) => agents.ListAsync(token);
    public Task<IReadOnlyList<AgentSummary>> SearchAsync(string query, CancellationToken token) => agents.SearchAsync(query, token);
}
