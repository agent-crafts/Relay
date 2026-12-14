namespace Relay.Infrastructure.Persistence;

internal sealed class McpCredentialRecord
{
    public Guid ServerId { get; set; }
    public string Endpoint { get; set; } = "";
    public string ProtectedToken { get; set; } = "";
    public DateTimeOffset ExpiresAtUtc { get; set; }
    public bool Revoked { get; set; }
}
