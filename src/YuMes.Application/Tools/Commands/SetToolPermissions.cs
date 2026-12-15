using Relay.Domain.Enums;
using Relay.Domain.Extensions;
using Relay.Domain.Repositories;
namespace Relay.Application.Tools.Commands;

public enum SetToolPermissionsResult { Saved, NotFound, Invalid, Conflict }

public sealed class SetToolPermissionsHandler(IToolRepository repository, IAgentRepository agents, IUnitOfWork work)
{
    public Task<SetToolPermissionsResult> HandleAsync(Guid id, IReadOnlyCollection<Guid> agentIds, CancellationToken token = default)
    {
        if (agentIds.Any(id => id == Guid.Empty)) return Task.FromResult(SetToolPermissionsResult.Invalid);
        return work.ExecuteAsync(async ct =>
        {
            var tool = await repository.GetByIdAsync(id, ct);
            if (tool is null) return SetToolPermissionsResult.NotFound;
            if (!await agents.ExistAllAsync(agentIds, ct)) return SetToolPermissionsResult.Invalid;
            foreach (var agentId in tool.Permissions.Select(p => p.AgentId).Except(agentIds).ToArray()) tool.RevokePermission(agentId);
            foreach (var agentId in agentIds.Distinct()) tool.GrantPermission(agentId);
            return SetToolPermissionsResult.Saved;
        }, SetToolPermissionsResult.Saved, _ => SetToolPermissionsResult.Conflict, token);
    }
}
