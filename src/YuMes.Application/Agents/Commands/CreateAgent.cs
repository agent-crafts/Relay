using YuMes.Domain.Extensions;
using YuMes.Domain.Entities;
using YuMes.Domain.Enums;
using YuMes.Domain.Repositories;

namespace YuMes.Application.Agents.Commands;

public sealed record CreateAgentCommand(string Name, AgentRole Role, string? Description);

public sealed class CreateAgentHandler(IAgentRepository agents, IUnitOfWork work)
{
    public Task<AgentSaveResult> HandleAsync(CreateAgentCommand command, CancellationToken token = default)
        => work.ExecuteAsync(ct => { agents.Add(Agent.Create(command.Name, command.Role, command.Description)); return Task.FromResult(AgentSaveResult.Saved); }, AgentSaveResult.Saved, failure => failure == PersistenceFailure.DuplicateAgentName ? AgentSaveResult.DuplicateName : AgentSaveResult.Conflict, token);
}