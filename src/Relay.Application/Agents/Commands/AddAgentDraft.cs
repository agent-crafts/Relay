using Relay.Domain.Repositories;

namespace Relay.Application.Agents.Commands;

public sealed record AddAgentDraftCommand(Guid AgentId, string Instructions, string Model, decimal Temperature);

public sealed class AddAgentDraftHandler(IAgentRepository agents)
{
    public async Task<AgentSaveResult> HandleAsync(AddAgentDraftCommand command, CancellationToken token = default)
    {
        var agent = await agents.GetAsync(command.AgentId, token);
        if (agent is null) return AgentSaveResult.NotFound;
        agent.AddDraft(command.Instructions, command.Model, command.Temperature);
        return await agents.TrySaveChangesAsync(token);
    }
}