using Relay.Domain.Enums;
using Relay.Domain.Extensions;
using Relay.Domain.Repositories;
namespace Relay.Application.Tools.Commands;
public sealed class SetToolUserPermissionsHandler(IToolRepository repository, IUnitOfWork work)
{
    public Task<SetToolPermissionsResult> HandleAsync(string name, IReadOnlyCollection<UserRole> roles, CancellationToken token = default)
    {
        if (roles.Any(role => !Enum.IsDefined(role))) return Task.FromResult(SetToolPermissionsResult.Invalid);
        return work.ExecuteAsync(async ct =>
        {
            var tool = await repository.GetByNameAsync(name, ct);
            if (tool is null) return SetToolPermissionsResult.NotFound;
            tool.SetUserPermissions(roles);
            return SetToolPermissionsResult.Saved;
        }, SetToolPermissionsResult.Saved, _ => SetToolPermissionsResult.Conflict, token);
    }
}
