using Relay.Agentic.Abstractions.Mcp.Authentication;
using Relay.Agentic.Abstractions.Mcp;

namespace Relay.Agentic.Tools.Mcp;

/// <summary>Discovers metadata from trusted MCP endpoints without retaining a live client.</summary>
internal sealed class McpToolDiscovery(McpClientFactory clientFactory) : IMcpToolDiscovery
{
    public async Task<IReadOnlyList<McpToolDescriptor>> DiscoverAsync(
        Uri endpoint,
        CancellationToken cancellationToken = default)
    {
        return await DiscoverCoreAsync(new McpConnectionDefinition(endpoint), null, cancellationToken);
    }

    public Task<IReadOnlyList<McpToolDescriptor>> DiscoverAuthenticatedAsync(
        McpConnectionDefinition connection,
        IMcpCredentialProvider credentialProvider,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(connection);
        ArgumentNullException.ThrowIfNull(credentialProvider);
        if (!connection.RequiresAuthentication)
            throw new ArgumentException("An authenticated MCP connection is required.", nameof(connection));

        return DiscoverCoreAsync(connection, credentialProvider, cancellationToken);
    }

    private async Task<IReadOnlyList<McpToolDescriptor>> DiscoverCoreAsync(
        McpConnectionDefinition connection,
        IMcpCredentialProvider? credentialProvider,
        CancellationToken cancellationToken)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(60));

        await using var scope = new McpClientScope(clientFactory, credentialProvider);
        var client = await scope.GetOrCreateAsync(connection, timeout.Token);
        var tools = await client.ListToolsAsync(cancellationToken: timeout.Token);

        return tools.Select(tool => new McpToolDescriptor(
            tool.Name,
            tool.Description,
            tool.JsonSchema.GetRawText())).ToArray();
    }
}
