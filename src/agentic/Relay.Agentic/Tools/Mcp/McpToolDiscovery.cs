using Relay.Agentic.Abstractions.Tools.Mcp;

namespace Relay.Agentic.Tools.Mcp;

/// <summary>Discovers metadata from trusted MCP endpoints without retaining a live client.</summary>
internal sealed class McpToolDiscovery(McpClientFactory clientFactory) : IMcpToolDiscovery
{
    public async Task<IReadOnlyList<McpToolDescriptor>> DiscoverAsync(
        Uri endpoint,
        CancellationToken cancellationToken = default)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(60));

        await using var client = await clientFactory.CreateAsync(endpoint, timeout.Token);
        var tools = await client.ListToolsAsync(cancellationToken: timeout.Token);

        return tools.Select(tool => new McpToolDescriptor(
            tool.Name,
            tool.Description,
            tool.JsonSchema.GetRawText())).ToArray();
    }
}
