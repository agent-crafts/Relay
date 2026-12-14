using Relay.Agentic.Abstractions.Tools.Mcp;
using Relay.Domain.Enums;
using Relay.Domain.Repositories;
using Relay.Domain.Services;

namespace Relay.Application.Tools.Mcp;

internal sealed class StoredMcpCredentialProvider(IMcpServerRepository servers, ISecretProtector protector) : IMcpCredentialProvider
{
    public async Task<string> GetBearerTokenAsync(McpConnectionDefinition connection, CancellationToken cancellationToken = default)
    {
        if (!Guid.TryParse(connection.CredentialReference, out var id))
            throw new UnauthorizedAccessException("Invalid MCP credential reference.");
        var server = await servers.SingleOrDefaultAsync(s => s.Id == id, cancellationToken);
        if (server is null || server.AuthenticationType != McpAuthenticationType.BearerToken ||
            server.ProtectedToken is null || server.ExpiresAtUtc <= DateTimeOffset.UtcNow ||
            new Uri(server.Endpoint).AbsoluteUri != connection.Endpoint.AbsoluteUri)
            throw new UnauthorizedAccessException("MCP credential is unavailable or unauthorized.");
        try { return protector.Unprotect(server.ProtectedToken, $"mcp:{id:D}:{connection.Endpoint.AbsoluteUri}"); }
        catch (System.Security.Cryptography.CryptographicException)
        { throw new UnauthorizedAccessException("MCP credential is unavailable or unauthorized."); }
    }
}
