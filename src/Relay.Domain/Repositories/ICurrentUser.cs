namespace Relay.Domain.Repositories;

public interface ICurrentUser
{
    Guid? UserId { get; }
}
