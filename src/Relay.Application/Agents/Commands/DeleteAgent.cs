using Relay.Application.Persistence;
using Relay.Domain.Repositories;

namespace Relay.Application.Agents.Commands;

public sealed record DeleteAgentCommand(Guid AgentId, string? ConfirmationName);

public sealed class DeleteAgentHandler(IAgentRepository agents, IUnitOfWork work)
{
    public Task<AgentSaveResult> HandleAsync(DeleteAgentCommand command, CancellationToken token = default) => work.ExecuteAsync(async ct =>
    {
        var agent = await agents.GetByIdAsync(command.AgentId, ct);
        if (agent is null) return AgentSaveResult.NotFound;
        if (!string.Equals(agent.Name, command.ConfirmationName, StringComparison.Ordinal)) return AgentSaveResult.ConfirmationMismatch;
        agent.SoftDelete();
        return AgentSaveResult.Saved;
    }, AgentSaveResult.Saved, failure => failure == PersistenceFailure.DuplicateAgentName ? AgentSaveResult.DuplicateName : AgentSaveResult.Conflict, token);
}