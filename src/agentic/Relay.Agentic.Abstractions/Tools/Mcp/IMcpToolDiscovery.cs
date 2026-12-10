namespace Relay.Agentic.Abstractions.Tools.Mcp;

/// <summary>Discovers tool metadata from a remote MCP server.</summary>
public interface IMcpToolDiscovery
{
    /// <summary>Lists remote tools without retaining a live client.</summary>
    /// <param name="endpoint">Trusted public HTTPS MCP endpoint.</param>
    /// <param name="cancellationToken">Token used to request cancellation of discovery.</param>
    /// <returns>Discovered tool names, descriptions and input schemas.</returns>
    Task<IReadOnlyList<McpToolDescriptor>> DiscoverAsync(
        Uri endpoint,
        CancellationToken cancellationToken = default);
}
