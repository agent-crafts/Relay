using YuMes.Agentic.Mcp.Authentication;

namespace YuMes.Agentic.Mcp;

/// <summary>Discovers tools exposed by remote MCP servers.</summary>
public interface IMcpToolDiscovery
{
    /// <summary>Discovers tool metadata without retaining a live client.</summary>
    /// <param name="connection">Trusted connection configuration.</param>
    /// <param name="credentialProvider">Optional execution-scoped override for authenticated discovery.</param>
    /// <param name="cancellationToken">Cancellation token for discovery.</param>
    Task<IReadOnlyList<McpToolMetadata>> DiscoverAsync(
        McpConnectionOptions connection,
        IMcpCredentialProvider? credentialProvider = null,
        CancellationToken cancellationToken = default);
}
