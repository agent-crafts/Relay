using Relay.Domain.Enums;
using Relay.Domain.Repositories;

namespace Relay.Application.Agents.Commands;

public sealed record UpdateAgentDraftCommand(Guid AgentId, Guid VersionId, string Instructions, string Model, decimal Temperature);

public sealed class UpdateAgentDraftHandler(IAgentRepository agents)
{
    public async Task<AgentSaveResult> HandleAsync(UpdateAgentDraftCommand command, CancellationToken token = default)
    {
        var agent = await agents.GetAsync(command.AgentId, token);
        var version = agent?.Versions.SingleOrDefault(v => v.Id == command.VersionId);
        if (agent is null || version is null) return AgentSaveResult.NotFound;
        if (version.Status != AgentVersionStatus.Draft) return AgentSaveResult.InvalidTransition;
        agent.UpdateDraft(version, command.Instructions, command.Model, command.Temperature);
        return await agents.TrySaveChangesAsync(token);
    }
}