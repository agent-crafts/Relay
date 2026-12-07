using Relay.Application.Persistence;
using Relay.Domain.Enums;
using Relay.Domain.Repositories;

namespace Relay.Application.Agents.Commands;

public sealed record ActivateAgentVersionCommand(Guid AgentId, Guid VersionId, string? ConfirmationName);

public sealed class ActivateAgentVersionHandler(IAgentRepository agents, IUnitOfWork work)
{
    public Task<AgentSaveResult> HandleAsync(ActivateAgentVersionCommand command, CancellationToken token = default) => work.ExecuteAsync(async ct =>
    {
        var agent = await agents.GetByIdAsync(command.AgentId, ct);
        var version = agent?.Versions.SingleOrDefault(v => v.Id == command.VersionId);
        if (agent is null || version is null) return AgentSaveResult.NotFound;
        if (!agent.CanActivate(version)) return AgentSaveResult.InvalidTransition;
        if (!string.Equals(agent.Name, command.ConfirmationName, StringComparison.Ordinal)) return AgentSaveResult.ConfirmationMismatch;
        var previous = agent.Versions.SingleOrDefault(v => v.Status == AgentVersionStatus.Active);
        agent.Activate(version);
        return await agents.ArchiveActiveVersionAsync(previous, ct) ? AgentSaveResult.Saved : AgentSaveResult.Conflict;
    }, AgentSaveResult.Saved, failure => failure == PersistenceFailure.DuplicateAgentName ? AgentSaveResult.DuplicateName : AgentSaveResult.Conflict, token);
}