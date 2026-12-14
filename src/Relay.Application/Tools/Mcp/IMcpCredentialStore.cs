namespace Relay.Application.Tools.Mcp;

/// <summary>Metadata safe to display to authorized administrators.</summary>
public sealed record McpCredentialMetadata(Guid ServerId, DateTimeOffset ExpiresAtUtc, bool Revoked);

/// <summary>Persistence boundary for server-bound credentials. Implementations must protect secrets at rest. Mutations are staged until the application commits its unit of work.</summary>
public interface IMcpCredentialStore
{
    Task<McpCredentialMetadata?> GetMetadataAsync(Guid serverId, CancellationToken cancellationToken);
    Task SaveAsync(Guid serverId, Uri endpoint, string bearerToken, DateTimeOffset expiresAtUtc,
        CancellationToken cancellationToken);
    Task RevokeAsync(Guid serverId, CancellationToken cancellationToken);
    Task<string> ResolveAsync(Guid serverId, Uri endpoint, CancellationToken cancellationToken);
}
