using Relay.Agentic.Tools.Mcp.Authentication;
using Relay.Agentic.Abstractions.Mcp.Authentication;
using ModelContextProtocol.Client;
using Relay.Agentic.Abstractions.Mcp;
using Relay.Agentic.Mcp.Transport;

namespace Relay.Agentic.Tools.Mcp;

/// <summary>Creates anonymous and authenticated MCP clients with public HTTPS outbound access only.</summary>
internal sealed class McpClientFactory(McpAuthenticationStrategyFactory strategyFactory) : IDisposable
{
    private readonly HttpClient _anonymousHttpClient = new(McpHttpHandlerFactory.Create());

    public async Task<McpClient> CreateAsync(
        McpConnectionOptions connection,
        IMcpCredentialProvider? credentialProvider = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(connection);
        McpHttpHandlerFactory.ValidatePublicAddress(connection.Endpoint);
        cancellationToken.ThrowIfCancellationRequested();

        var httpClient = CreateHttpClient(connection, credentialProvider);
        var ownsHttpClient = connection.RequiresAuthentication;

        try
        {
            var transport = CreateTransport(connection.Endpoint, httpClient, ownsHttpClient);
            return await McpClient.CreateAsync(transport, cancellationToken: cancellationToken);
        }
        catch
        {
            if (ownsHttpClient)
                httpClient.Dispose();

            throw;
        }
    }

    private HttpClient CreateHttpClient(
        McpConnectionOptions connection,
        IMcpCredentialProvider? credentialProvider)
    {
        if (!connection.RequiresAuthentication)
            return _anonymousHttpClient;

        var provider = credentialProvider
            ?? throw new UnauthorizedAccessException("MCP credential provider is required.");

        return new HttpClient(new McpAuthenticationHandler(
            connection, provider, strategyFactory, McpHttpHandlerFactory.Create()));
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
