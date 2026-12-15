using YuMes.Agentic.Mcp.Clients;
using YuMes.Agentic.Abstractions.Mcp;
using YuMes.Agentic.Abstractions.Mcp.Authentication;

namespace YuMes.Agentic.Mcp.Tools;

/// <summary>Discovers metadata from trusted MCP endpoints without retaining a live client.</summary>
internal sealed class McpToolDiscovery(
    McpClientFactory clientFactory,
    IMcpCredentialProvider? defaultCredentialProvider = null) : IMcpToolDiscovery
{
    public async Task<IReadOnlyList<McpToolMetadata>> DiscoverAsync(
        McpConnectionOptions connection,
        IMcpCredentialProvider? credentialProvider = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(connection);

        if (!connection.RequiresAuthentication && credentialProvider is not null)
            throw new ArgumentException("An authenticated MCP connection is required for a credential override.", nameof(connection));

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(60));

        var effectiveCredentialProvider = connection.RequiresAuthentication
            ? credentialProvider ?? defaultCredentialProvider
            : null;

        await using var client = await clientFactory.CreateAsync(
            connection,
            effectiveCredentialProvider,
            timeout.Token);

        var tools = await client.ListToolsAsync(cancellationToken: timeout.Token);

        return tools.Select(tool => new McpToolMetadata(
            tool.Name,
            tool.Description,
            tool.JsonSchema.GetRawText())).ToArray();
    }
}
