using ModelContextProtocol.Client;

namespace Relay.Agentic.Tools.Mcp;

/// <summary>Creates initialized clients for trusted MCP endpoints.
/// The caller owns the returned client and must dispose it asynchronously.
/// Do not expose this factory to untrusted endpoints without an outbound network policy.
/// </summary>
internal sealed class McpClientFactory(IEnumerable<string> trustedEndpoints)
{
    private readonly HashSet<string> _trustedEndpoints = new(trustedEndpoints, StringComparer.Ordinal);
    public async Task<McpClient> CreateAsync(
        Uri endpoint,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(endpoint);
        if (!endpoint.IsAbsoluteUri ||
            endpoint.Scheme != Uri.UriSchemeHttps ||
            string.IsNullOrEmpty(endpoint.Host) ||
            !string.IsNullOrEmpty(endpoint.UserInfo) ||
            !string.IsNullOrEmpty(endpoint.Fragment) ||
            endpoint.IsLoopback)
            throw new ArgumentException("An absolute HTTPS MCP endpoint without credentials or fragment is required.", nameof(endpoint));

        cancellationToken.ThrowIfCancellationRequested();
        if (!_trustedEndpoints.Contains(endpoint.AbsoluteUri))
            throw new UnauthorizedAccessException("MCP endpoint is not configured as trusted.");

        var transport = new HttpClientTransport(new HttpClientTransportOptions
        {
            Endpoint = endpoint,
            TransportMode = HttpTransportMode.StreamableHttp,
            ConnectionTimeout = TimeSpan.FromSeconds(30)
        });

        return await McpClient.CreateAsync(transport, cancellationToken: cancellationToken);
    }
}
