namespace Relay.Domain.Services;

public interface IApplicationContext
{
    Guid? UserId { get; }
    Guid? ProjectId => null;
}
