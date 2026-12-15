using Relay.Domain.Enums;
using Relay.Agentic.Abstractions.Tools.Mcp.Authentication;

namespace Relay.Web.Authentication;

public sealed record PendingMcpConnection(
    string Name,
    string Endpoint,
    McpAuthenticationType AuthenticationType,
    string? BearerToken,
    DateTimeOffset? ExpiresAtUtc)
{
    public string? Username { get; init; }
    public string? Password { get; init; }
    public string? ApiKeyHeader { get; init; }
    public string? ApiKey { get; init; }

    public McpCredential? CreateCredential() => AuthenticationType switch
    {
        McpAuthenticationType.BearerToken when BearerToken is not null => new BearerCredential(BearerToken),
        McpAuthenticationType.Basic when Username is not null && Password is not null => new BasicCredential(Username, Password),
        McpAuthenticationType.ApiKey when ApiKeyHeader is not null && ApiKey is not null => new ApiKeyCredential(ApiKeyHeader, ApiKey),
        _ => null
    };

    public override string ToString() => nameof(PendingMcpConnection);
}
