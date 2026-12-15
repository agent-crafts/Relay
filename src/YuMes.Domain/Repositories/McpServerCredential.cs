using Relay.Domain.Enums;

namespace Relay.Domain.Repositories;

public sealed record McpServerCredential(
    string Endpoint,
    McpAuthenticationType AuthenticationType,
    string? ProtectedCredential,
    DateTimeOffset? ExpiresAtUtc);
