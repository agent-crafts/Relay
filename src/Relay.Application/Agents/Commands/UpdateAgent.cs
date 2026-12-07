using Relay.Application.Persistence;
using Relay.Domain.Enums;
using Relay.Domain.Repositories;

namespace Relay.Application.Agents.Commands;

public sealed record UpdateAgentCommand(Guid AgentId, string Name, AgentRole Role, string? Description);

public sealed class UpdateAgentHandler(IAgentRepository agents, IUnitOfWork work)
{
    public Task<AgentSaveResult> HandleAsync(UpdateAgentCommand command, CancellationToken token = default) => work.ExecuteAsync(async ct =>
    {
        var agent = await agents.GetByIdAsync(command.AgentId, ct);
        if (agent is null) return AgentSaveResult.NotFound;
        agent.Update(command.Name, command.Role, command.Description, agent.Status);
        return AgentSaveResult.Saved;
    }, AgentSaveResult.Saved, failure => failure == PersistenceFailure.DuplicateAgentName ? AgentSaveResult.DuplicateName : AgentSaveResult.Conflict, token);
}