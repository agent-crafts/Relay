using Relay.Domain.Enums;
using Relay.Domain.Extensions;
using Relay.Domain.Repositories;
namespace Relay.Application.Tools.Commands;

public enum SetToolPermissionsResult { Saved, NotFound, Invalid, Conflict }

public sealed class SetToolPermissionsHandler(IToolRepository repository, IUnitOfWork work)
{
    public Task<SetToolPermissionsResult> HandleAsync(string name, IReadOnlyCollection<AgentRole> roles, CancellationToken token = default)
    {
        if (roles.Any(role => !Enum.IsDefined(role))) return Task.FromResult(SetToolPermissionsResult.Invalid);
        return work.ExecuteAsync(async ct =>
        {
            var tool = await repository.GetByNameAsync(name, ct);
            if (tool is null) return SetToolPermissionsResult.NotFound;
            foreach (var role in tool.Permissions.Select(p => p.Role).Except(roles).ToArray()) tool.RevokePermission(role);
            foreach (var role in roles.Distinct()) tool.GrantPermission(role);
            return SetToolPermissionsResult.Saved;
        }, SetToolPermissionsResult.Saved, _ => SetToolPermissionsResult.Conflict, token);
    }
}
