namespace Relay.Domain.Entities;

public abstract class Base
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAtUtc { get; private set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAtUtc { get; private set; }

    protected void MarkUpdated() => UpdatedAtUtc = DateTimeOffset.UtcNow;
}