using Relay.Agentic.Abstractions.Mcp.Authentication;
using ModelContextProtocol.Client;
using Relay.Agentic.Abstractions.Mcp;

namespace Relay.Agentic.Tools.Mcp;

/// <summary>Owns MCP clients for one agent run using trusted connection identities.
/// Resolve sequentially before running the agent; dispose after execution completes.
/// </summary>
internal sealed class McpClientScope(McpClientFactory clientFactory, IMcpCredentialProvider? credentialProvider = null) : IAsyncDisposable
{
    private readonly Dictionary<(string Endpoint, string? CredentialReference), McpClient> _clients = new();
    private bool _disposed;

    public Task<McpClient> GetOrCreateAsync(
        Uri endpoint,
        CancellationToken cancellationToken = default) =>
        GetOrCreateAsync(new McpConnectionOptions(endpoint), cancellationToken);

    public async Task<McpClient> GetOrCreateAsync(
        McpConnectionOptions connection,
        CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentNullException.ThrowIfNull(connection);
        cancellationToken.ThrowIfCancellationRequested();

        var key = McpConnectionIdentity.GetKey(connection);
        if (_clients.TryGetValue(key, out var existing))
            return existing;

        var client = connection.RequiresAuthentication
            ? await clientFactory.CreateAuthenticatedAsync(connection,
                credentialProvider ?? throw new UnauthorizedAccessException("MCP credential provider is required."),
                cancellationToken)
            : await clientFactory.CreateAsync(connection.Endpoint, cancellationToken);

        _clients.Add(key, client);
        return client;
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed)
            return;

        _disposed = true;
        var failures = new List<Exception>();

        foreach (var client in _clients.Values)
        {
            try
            {
                await client.DisposeAsync();
            }
            catch (Exception exception)
            {
                failures.Add(exception);
            }
        }

        _clients.Clear();

        if (failures.Count > 0)
            throw new AggregateException("Failed to dispose MCP clients.", failures);
    }
}
