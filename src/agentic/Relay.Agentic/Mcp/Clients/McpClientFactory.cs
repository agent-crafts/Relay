using Relay.Agentic.Abstractions.Mcp.Authentication;
using ModelContextProtocol.Client;
using Relay.Agentic.Abstractions.Mcp;
using Relay.Agentic.Mcp.Transport;

namespace Relay.Agentic.Tools.Mcp;

/// <summary>Creates anonymous and authenticated MCP clients with public HTTPS outbound access only.</summary>
internal sealed class McpClientFactory : IDisposable
{
    private readonly HttpClient _anonymousHttpClient = new(McpHttpHandlerFactory.Create());

    public async Task<McpClient> CreateAsync(Uri endpoint, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(endpoint);
        if (!endpoint.IsAbsoluteUri || endpoint.Scheme != Uri.UriSchemeHttps ||
            endpoint.Port != 443 || string.IsNullOrEmpty(endpoint.Host) ||
            !string.IsNullOrEmpty(endpoint.UserInfo) || !string.IsNullOrEmpty(endpoint.Fragment) ||
            endpoint.IsLoopback)
            throw new ArgumentException("A public HTTPS MCP endpoint on port 443 is required.", nameof(endpoint));

        McpHttpHandlerFactory.ValidatePublicAddress(endpoint);

        cancellationToken.ThrowIfCancellationRequested();
        var transport = CreateTransport(endpoint, _anonymousHttpClient, ownsHttpClient: false);
        return await McpClient.CreateAsync(transport, cancellationToken: cancellationToken);
    }

    public async Task<McpClient> CreateAuthenticatedAsync(
        McpConnectionOptions connection,
        IMcpCredentialProvider credentialProvider,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(connection);
        ArgumentNullException.ThrowIfNull(credentialProvider);
        if (!connection.RequiresAuthentication)
            throw new ArgumentException("An authenticated MCP connection is required.", nameof(connection));

        McpHttpHandlerFactory.ValidatePublicAddress(connection.Endpoint);

        cancellationToken.ThrowIfCancellationRequested();
        var http = new HttpClient(new McpAuthenticationHandler(
            connection, credentialProvider, McpHttpHandlerFactory.Create()));
        try
        {
            var transport = CreateTransport(connection.Endpoint, http, ownsHttpClient: true);
            return await McpClient.CreateAsync(transport, cancellationToken: cancellationToken);
        }
        catch
        {
            http.Dispose();
            throw;
        }
    }

    private static HttpClientTransport CreateTransport(Uri endpoint, HttpClient httpClient, bool ownsHttpClient) =>
        new(new HttpClientTransportOptions
        {
            Endpoint = endpoint,
            TransportMode = HttpTransportMode.StreamableHttp,
            ConnectionTimeout = TimeSpan.FromSeconds(30)
        }, httpClient, ownsHttpClient: ownsHttpClient);

    public void Dispose() => _anonymousHttpClient.Dispose();
}
