namespace Relay.Agentic.Abstractions.Tools.Mcp;

public interface IMcpToolDiscovery
{
    Task<IReadOnlyList<McpToolDescriptor>> DiscoverAsync(
        Uri endpoint,
        CancellationToken cancellationToken = default);
}
