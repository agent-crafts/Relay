using ModelContextProtocol.Client;

namespace Relay.Agentic.Tools.Mcp;

/// <summary>Owns MCP clients for one agent run using trusted, anonymous endpoints.
/// Resolve sequentially before running the agent; dispose after execution completes.
/// </summary>
internal sealed class McpClientScope(McpClientFactory clientFactory) : IAsyncDisposable
{
    private readonly Dictionary<string, McpClient> _clients = new(StringComparer.Ordinal);
    private bool _disposed;

    public async Task<McpClient> GetOrCreateAsync(
        Uri endpoint,
        CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentNullException.ThrowIfNull(endpoint);
        cancellationToken.ThrowIfCancellationRequested();

        if (!endpoint.IsAbsoluteUri)
            throw new ArgumentException("An absolute MCP endpoint is required.", nameof(endpoint));

        var key = endpoint.AbsoluteUri;
        if (_clients.TryGetValue(key, out var existing))
            return existing;

        var client = await clientFactory.CreateAsync(endpoint, cancellationToken);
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
