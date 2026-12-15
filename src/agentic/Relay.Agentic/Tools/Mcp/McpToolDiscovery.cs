using Relay.Agentic.Abstractions.Mcp.Authentication;
using Relay.Agentic.Abstractions.Mcp;

namespace Relay.Agentic.Tools.Mcp;

/// <summary>Discovers metadata from trusted MCP endpoints without retaining a live client.</summary>
internal sealed class McpToolDiscovery(McpClientFactory clientFactory, IMcpCredentialProvider? defaultCredentialProvider = null) : IMcpToolDiscovery
{
    public async Task<IReadOnlyList<McpToolDescriptor>> DiscoverAsync(
        McpConnectionDefinition connection,
        IMcpCredentialProvider? credentialProvider = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(connection);
        if (!connection.RequiresAuthentication && credentialProvider is not null)
            throw new ArgumentException("An authenticated MCP connection is required for a credential override.", nameof(connection));

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(60));

        await using var scope = new McpClientScope(clientFactory, connection.RequiresAuthentication ? credentialProvider ?? defaultCredentialProvider : null);
        var client = await scope.GetOrCreateAsync(connection, timeout.Token);
        var tools = await client.ListToolsAsync(cancellationToken: timeout.Token);

        return tools.Select(tool => new McpToolDescriptor(
            tool.Name,
            tool.Description,
            tool.JsonSchema.GetRawText())).ToArray();
    }
}
