using Relay.Application.Persistence;
using Relay.Domain.Enums;
using Relay.Domain.Repositories;

namespace Relay.Application.Users.Commands;

public sealed record UpdateUserAccessCommand(Guid OwnerId, Guid UserId, UserRole Role, bool Active);

public sealed class UpdateUserAccessHandler(IUserRepository users, IUnitOfWork work)
{
    public Task<bool> HandleAsync(UpdateUserAccessCommand command, CancellationToken token = default) =>
        work.ExecuteAsync(ct => users.SetAccessAsync(command.OwnerId, command.UserId, command.Role, command.Active, ct), true, _ => false, token);
}