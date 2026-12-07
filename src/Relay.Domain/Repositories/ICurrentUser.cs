namespace Relay.Domain.Repositories;

public interface IApplicationContext
{
    Guid? UserId { get; }
}
