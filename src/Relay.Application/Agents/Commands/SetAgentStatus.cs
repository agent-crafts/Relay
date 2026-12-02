using Relay.Domain.Enums;
using Relay.Domain.Repositories;

namespace Relay.Application.Agents.Commands;

public sealed record SetAgentStatusCommand(Guid AgentId, AgentStatus Status, string? ConfirmationName);

public sealed class SetAgentStatusHandler(IAgentRepository agents)
{
    public async Task<AgentSaveResult> HandleAsync(SetAgentStatusCommand command, CancellationToken token = default)
    {
        var agent = await agents.GetAsync(command.AgentId, token);
        if (agent is null) return AgentSaveResult.NotFound;
        if (!string.Equals(agent.Name, command.ConfirmationName, StringComparison.Ordinal))
            return AgentSaveResult.ConfirmationMismatch;
        agent.Update(agent.Name, agent.Role, agent.Description, command.Status);
        return await agents.TrySaveChangesAsync(token);
    }
}