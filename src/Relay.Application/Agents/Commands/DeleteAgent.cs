using Relay.Domain.Repositories;

namespace Relay.Application.Agents.Commands;

public sealed record DeleteAgentCommand(Guid AgentId, string? ConfirmationName);

public sealed class DeleteAgentHandler(IAgentRepository agents)
{
    public async Task<AgentSaveResult> HandleAsync(DeleteAgentCommand command, CancellationToken token = default)
    {
        var agent = await agents.GetAsync(command.AgentId, token);
        if (agent is null) return AgentSaveResult.NotFound;
        if (!string.Equals(agent.Name, command.ConfirmationName, StringComparison.Ordinal)) return AgentSaveResult.ConfirmationMismatch;
        agent.SoftDelete();
        return await agents.TrySaveChangesAsync(token);
    }
}