namespace Relay.Infrastructure.Persistence;

internal sealed class McpCredentialRecord
{
    private McpCredentialRecord() { }

    public Guid ServerId { get; private set; }
    public string Endpoint { get; private set; } = "";
    public string ProtectedToken { get; private set; } = "";
    public DateTimeOffset ExpiresAtUtc { get; private set; }
    public bool Revoked { get; private set; }

    public static McpCredentialRecord Create(Guid serverId) => new() { ServerId = serverId };

    public void Rotate(string endpoint, string protectedToken, DateTimeOffset expiresAtUtc)
    {
        Endpoint = endpoint;
        ProtectedToken = protectedToken;
        ExpiresAtUtc = expiresAtUtc.ToUniversalTime();
        Revoked = false;
    }

    public void Revoke()
    {
        Revoked = true;
        ProtectedToken = "";
    }
}
