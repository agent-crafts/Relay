namespace Relay.Domain.Entities;

public sealed class McpCredential : Base
{
    private McpCredential() { }

    public Guid McpServerId { get; private set; }
    public string ProtectedToken { get; private set; } = "";
    public DateTimeOffset? ExpiresAtUtc { get; private set; }

    public static McpCredential Create(Guid mcpServerId, string protectedToken, DateTimeOffset? expiresAtUtc)
    {
        if (mcpServerId == Guid.Empty) throw new ArgumentException("Invalid server ID.", nameof(mcpServerId));
        var credential = new McpCredential { McpServerId = mcpServerId };
        credential.Rotate(protectedToken, expiresAtUtc);
        return credential;
    }

    public void Rotate(string protectedToken, DateTimeOffset? expiresAtUtc)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(protectedToken);
        if (expiresAtUtc <= DateTimeOffset.UtcNow)
            throw new ArgumentException("Invalid credential settings.");
        ProtectedToken = protectedToken;
        ExpiresAtUtc = expiresAtUtc?.ToUniversalTime();
        MarkUpdated();
    }

}
