using Relay.Agentic.Abstractions.Mcp.Authentication;
using Mediator;
using Relay.Agentic.Abstractions.Mcp;
using Relay.Domain.Entities;
using Relay.Domain.Enums;

namespace Relay.Application.Tools.Mcp.Queries;

public sealed record DiscoverMcpServerToolsQuery(McpServer Server) : IQuery<IReadOnlyList<McpToolDescriptor>>;

public sealed class DiscoverMcpServerToolsHandler(
    IMcpToolDiscovery discovery,
    IMcpCredentialProvider? credentialProvider = null)
    : IQueryHandler<DiscoverMcpServerToolsQuery, IReadOnlyList<McpToolDescriptor>>
{
    public async ValueTask<IReadOnlyList<McpToolDescriptor>> Handle(DiscoverMcpServerToolsQuery query, CancellationToken token)
    {
        var server = query.Server;
        var endpoint = new Uri(server.Endpoint, UriKind.Absolute);

        if (server.AuthenticationType == McpAuthenticationType.None)
            return await discovery.DiscoverAsync(new McpConnectionDefinition(endpoint), cancellationToken: token);

        if (server.AuthenticationType is not (McpAuthenticationType.BearerToken or McpAuthenticationType.Basic or McpAuthenticationType.ApiKey) ||
            credentialProvider is null ||
            server.ProtectedCredential is null ||
            server.ExpiresAtUtc <= DateTimeOffset.UtcNow)
            throw new UnauthorizedAccessException("MCP credential is unavailable or expired.");

        var connection = new McpConnectionDefinition(endpoint, server.Id.ToString("D"));

        return await discovery.DiscoverAsync(connection, credentialProvider, token);
    }
}
