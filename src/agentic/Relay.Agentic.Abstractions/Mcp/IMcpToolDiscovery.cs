using Relay.Agentic.Abstractions.Mcp.Authentication;

namespace Relay.Agentic.Abstractions.Mcp;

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

    /// <summary>Discovers tools using a trusted authenticated connection and execution-scoped provider.</summary>
    Task<IReadOnlyList<McpToolDescriptor>> DiscoverAuthenticatedAsync(
        McpConnectionDefinition connection,
        IMcpCredentialProvider credentialProvider,
        CancellationToken cancellationToken = default) =>
        throw new NotSupportedException("Authenticated MCP discovery is not supported by this implementation.");
}
