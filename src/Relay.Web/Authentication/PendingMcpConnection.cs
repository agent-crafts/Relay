using Relay.Domain.Enums;

namespace Relay.Web.Authentication;

public sealed record PendingMcpConnection(
    string Name,
    string Endpoint,
    McpAuthenticationType AuthenticationType,
    string? BearerToken,
    DateTimeOffset? ExpiresAtUtc);
