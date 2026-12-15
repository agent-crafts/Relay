using Relay.Agentic.Abstractions.Mcp.Authentication;
using ModelContextProtocol.Client;
using Relay.Agentic.Abstractions.Mcp;

namespace Relay.Agentic.Tools.Mcp;

/// <summary>
/// Reuses MCP clients by connection identity within a single execution or discovery scope.
/// Clients must be resolved sequentially and are disposed when the scope ends.
/// </summary>
internal sealed class McpClientScope(
    McpClientFactory clientFactory,
    IMcpCredentialProvider? credentialProvider = null) : IAsyncDisposable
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

        var connectionKey = McpConnectionIdentity.GetKey(connection);
        if (_clients.TryGetValue(connectionKey, out var existingClient))
            return existingClient;

        var client = await CreateClientAsync(connection, cancellationToken);
        _clients.Add(connectionKey, client);
        return client;
    }

    private Task<McpClient> CreateClientAsync(
        McpConnectionOptions connection,
        CancellationToken cancellationToken)
    {
        if (!connection.RequiresAuthentication)
            return clientFactory.CreateAsync(connection.Endpoint, cancellationToken);

        var provider = credentialProvider
            ?? throw new UnauthorizedAccessException("MCP credential provider is required.");

        return clientFactory.CreateAuthenticatedAsync(connection, provider, cancellationToken);
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed)
            return;

        _disposed = true;
        var disposalErrors = new List<Exception>();

        foreach (var client in _clients.Values)
        {
            try
            {
                await client.DisposeAsync();
            }
            catch (Exception exception)
            {
                disposalErrors.Add(exception);
            }
        }

        _clients.Clear();

        if (disposalErrors.Count > 0)
            throw new AggregateException("Failed to dispose MCP clients.", disposalErrors);
    }
}
