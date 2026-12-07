using Relay.Application.Persistence;
using Relay.Domain.Repositories;

namespace Relay.Application.Agents.Commands;

public sealed record AddAgentDraftCommand(Guid AgentId, string Instructions, string Model, decimal Temperature);

public sealed class AddAgentDraftHandler(IAgentRepository agents, IUnitOfWork work)
{
    public Task<AgentSaveResult> HandleAsync(AddAgentDraftCommand command, CancellationToken token = default) => work.ExecuteAsync(async ct =>
    {
        var agent = await agents.GetByIdAsync(command.AgentId, ct);
        if (agent is null) return AgentSaveResult.NotFound;
        agent.AddDraft(command.Instructions, command.Model, command.Temperature);
        return AgentSaveResult.Saved;
    }, AgentSaveResult.Saved, failure => failure == PersistenceFailure.DuplicateAgentName ? AgentSaveResult.DuplicateName : AgentSaveResult.Conflict, token);
}