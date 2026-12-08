using Relay.Domain.Enums;
using Relay.Domain.Extensions;
using Relay.Domain.Repositories;
namespace Relay.Application.Tools.Commands;

public enum SetToolPermissionsResult { Saved, NotFound, Invalid, Conflict }

public sealed class SetToolPermissionsHandler(IToolRepository repository, IAgentRepository agents, IUnitOfWork work)
{
    public Task<SetToolPermissionsResult> HandleAsync(string name, IReadOnlyCollection<Guid> agentIds, CancellationToken token = default)
    {
        if (agentIds.Any(id => id == Guid.Empty)) return Task.FromResult(SetToolPermissionsResult.Invalid);
        return work.ExecuteAsync(async ct =>
        {
            var tool = await repository.GetByNameAsync(name, ct);
            if (tool is null) return SetToolPermissionsResult.NotFound;
            var validIds = (await agents.ListAsync(ct)).Select(a => a.Id).ToHashSet();
            if (agentIds.Any(id => !validIds.Contains(id))) return SetToolPermissionsResult.Invalid;
            foreach (var id in tool.Permissions.Select(p => p.AgentId).Except(agentIds).ToArray()) tool.RevokePermission(id);
            foreach (var id in agentIds.Distinct()) tool.GrantPermission(id);
            return SetToolPermissionsResult.Saved;
        }, SetToolPermissionsResult.Saved, _ => SetToolPermissionsResult.Conflict, token);
    }
}
