namespace Relay.Domain.Entities;

public sealed class McpCredential : Base
{
    private McpCredential() { }

    public Guid McpServerId { get; private set; }
    public string Endpoint { get; private set; } = "";
    public string ProtectedToken { get; private set; } = "";
    public DateTimeOffset ExpiresAtUtc { get; private set; }
    public bool Revoked { get; private set; }

    public static McpCredential Create(Guid mcpServerId, string endpoint, string protectedToken, DateTimeOffset expiresAtUtc)
    {
        if (mcpServerId == Guid.Empty) throw new ArgumentException("Invalid server ID.", nameof(mcpServerId));
        var credential = new McpCredential { McpServerId = mcpServerId };
        credential.Rotate(endpoint, protectedToken, expiresAtUtc);
        return credential;
    }

    public void Rotate(string endpoint, string protectedToken, DateTimeOffset expiresAtUtc)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(endpoint);
        ArgumentException.ThrowIfNullOrWhiteSpace(protectedToken);
        if (endpoint.Length > McpServer.EndpointLimit || expiresAtUtc <= DateTimeOffset.UtcNow)
            throw new ArgumentException("Invalid credential settings.");
        Endpoint = endpoint;
        ProtectedToken = protectedToken;
        ExpiresAtUtc = expiresAtUtc.ToUniversalTime();
        Revoked = false;
        MarkUpdated();
    }

    public void Revoke()
    {
        if (Revoked) return;
        Revoked = true;
        ProtectedToken = "";
        MarkUpdated();
    }
}
