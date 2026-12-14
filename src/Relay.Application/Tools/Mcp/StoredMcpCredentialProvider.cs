using System.Security.Cryptography;
using Relay.Agentic.Abstractions.Tools.Mcp;
using Relay.Domain.Enums;
using Relay.Domain.Repositories;
using Relay.Domain.Services;

namespace Relay.Application.Tools.Mcp;

internal sealed class StoredMcpCredentialProvider(
    IMcpServerRepository servers,
    ISecretProtector protector) : IMcpCredentialProvider
{
    private const string UnavailableCredential = "MCP credential is unavailable or unauthorized.";

    public async Task<string> GetBearerTokenAsync(
        McpConnectionDefinition connection,
        CancellationToken cancellationToken = default)
    {
        if (!Guid.TryParse(connection.CredentialReference, out var serverId))
            throw new UnauthorizedAccessException("Invalid MCP credential reference.");

        var server = await servers.SingleOrDefaultAsync(candidate => candidate.Id == serverId, cancellationToken);
        var endpoint = connection.Endpoint.AbsoluteUri;

        if (server is null ||
            server.AuthenticationType != McpAuthenticationType.BearerToken ||
            server.ProtectedToken is null ||
            server.ExpiresAtUtc <= DateTimeOffset.UtcNow ||
            new Uri(server.Endpoint).AbsoluteUri != endpoint)
            throw new UnauthorizedAccessException(UnavailableCredential);

        try
        {
            return protector.Unprotect(server.ProtectedToken, $"mcp:{serverId:D}:{endpoint}");
        }
        catch (CryptographicException)
        {
            throw new UnauthorizedAccessException(UnavailableCredential);
        }
    }
}
