using Relay.Domain.Entities;
using Relay.Domain.Enums;
using Relay.Domain.Repositories;

namespace Relay.Application.Agents.Commands;

public sealed record CreateAgentCommand(string Name, AgentRole Role, string? Description);

public sealed class CreateAgentHandler(IAgentRepository agents)
{
    public Task<AgentSaveResult> HandleAsync(CreateAgentCommand command, CancellationToken token = default)
        => agents.AddAsync(Agent.Create(command.Name, command.Role, command.Description), token);
}