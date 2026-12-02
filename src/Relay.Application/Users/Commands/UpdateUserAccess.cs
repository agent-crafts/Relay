using Relay.Domain.Enums;
using Relay.Domain.Repositories;

namespace Relay.Application.Users.Commands;

public sealed record UpdateUserAccessCommand(Guid OwnerId, Guid UserId, UserRole Role, bool Active);

public sealed class UpdateUserAccessHandler(IUserRepository users)
{
    public Task<bool> HandleAsync(UpdateUserAccessCommand command, CancellationToken token = default) =>
        users.SetAccessAsync(command.OwnerId, command.UserId, command.Role, command.Active, token);
}