using Relay.Agentic.Abstractions.Tools.Mcp;
using Relay.Domain.Entities;
using Relay.Domain.Enums;

namespace Relay.Application.Tools.Mcp.Queries;

public sealed class DiscoverMcpServerToolsHandler(
    IMcpToolDiscovery discovery,
    IMcpCredentialProvider? credentialProvider = null)
{
    public Task<IReadOnlyList<McpToolDescriptor>> HandleAsync(McpServer server, CancellationToken token)
    {
        var endpoint = new Uri(server.Endpoint, UriKind.Absolute);

        if (server.AuthenticationType == McpAuthenticationType.None)
            return discovery.DiscoverAsync(endpoint, token);

        if (server.AuthenticationType != McpAuthenticationType.BearerToken ||
            credentialProvider is null ||
            server.ProtectedToken is null ||
            server.ExpiresAtUtc <= DateTimeOffset.UtcNow)
            throw new UnauthorizedAccessException("MCP credential is unavailable or expired.");

        var connection = new McpConnectionDefinition(endpoint, server.Id.ToString("D"));

        return discovery.DiscoverAuthenticatedAsync(connection, credentialProvider, token);
    }
}
