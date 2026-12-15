using ModelContextProtocol.Client;
using Relay.Agentic.Abstractions.Mcp;
using Relay.Agentic.Abstractions.Mcp.Authentication;

namespace Relay.Agentic.Tools.Mcp;

/// <summary>
/// Owns and reuses MCP clients within a single agent run or tool discovery operation.
/// </summary>
/// <remarks>Resolve clients sequentially. This scope is not thread-safe.</remarks>
internal sealed class McpClientScope(
    McpClientFactory clientFactory,
    IMcpCredentialProvider? credentialProvider = null) : IAsyncDisposable
{
    private readonly Dictionary<(string Endpoint, string? CredentialReference), McpClient> _clients = new();
    private bool _isDisposed;

    /// <summary>Returns a cached client or creates one for the specified connection.</summary>
    public async Task<McpClient> GetOrCreateAsync(
        McpConnectionOptions connection,
        CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);
        ArgumentNullException.ThrowIfNull(connection);
        cancellationToken.ThrowIfCancellationRequested();

        var connectionKey = McpConnectionIdentity.GetKey(connection);
        if (_clients.TryGetValue(connectionKey, out var existingClient))
            return existingClient;

        var newClient = await clientFactory.CreateAsync(
            connection, credentialProvider, cancellationToken);

        _clients.Add(connectionKey, newClient);
        return newClient;
    }

    /// <summary>Disposes all owned clients, reporting any cleanup failures together.</summary>
    public async ValueTask DisposeAsync()
    {
        if (_isDisposed)
            return;

        _isDisposed = true;
        var disposalErrors = new List<Exception>();

        // Attempt every cleanup even if an individual client fails to dispose.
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
