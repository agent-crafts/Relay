using Relay.Application.Persistence;
using Relay.Domain.Enums;
using Relay.Domain.Repositories;

namespace Relay.Application.Agents.Commands;

public sealed record UpdateAgentDraftCommand(Guid AgentId, Guid VersionId, string Instructions, string Model, decimal Temperature);

public sealed class UpdateAgentDraftHandler(IAgentRepository agents, IUnitOfWork work)
{
    public Task<AgentSaveResult> HandleAsync(UpdateAgentDraftCommand command, CancellationToken token = default) => work.ExecuteAsync(async ct =>
    {
        var agent = await agents.GetByIdAsync(command.AgentId, ct);
        var version = agent?.Versions.SingleOrDefault(v => v.Id == command.VersionId);
        if (agent is null || version is null) return AgentSaveResult.NotFound;
        if (version.Status != AgentVersionStatus.Draft) return AgentSaveResult.InvalidTransition;
        agent.UpdateDraft(version, command.Instructions, command.Model, command.Temperature);
        return AgentSaveResult.Saved;
    }, AgentSaveResult.Saved, failure => failure == PersistenceFailure.DuplicateAgentName ? AgentSaveResult.DuplicateName : AgentSaveResult.Conflict, token);
}