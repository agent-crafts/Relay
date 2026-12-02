using Relay.Domain.Enums;
using Relay.Domain.Repositories;

namespace Relay.Application.Agents.Commands;

public sealed record UpdateAgentCommand(Guid AgentId, string Name, AgentRole Role, string? Description);

public sealed class UpdateAgentHandler(IAgentRepository agents)
{
    public async Task<AgentSaveResult> HandleAsync(UpdateAgentCommand command, CancellationToken token = default)
    {
        var agent = await agents.GetAsync(command.AgentId, token);
        if (agent is null) return AgentSaveResult.NotFound;
        agent.Update(command.Name, command.Role, command.Description, agent.Status);
        return await agents.TrySaveChangesAsync(token);
    }
}