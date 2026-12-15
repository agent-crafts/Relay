using Relay.Agentic.Abstractions.Mcp.Authentication;
using ModelContextProtocol.Client;
using Relay.Agentic.Abstractions.Mcp;
using System.Net;
using System.Net.Sockets;

namespace Relay.Agentic.Tools.Mcp;

/// <summary>Creates anonymous and authenticated MCP clients with public HTTPS outbound access only.</summary>
internal sealed class McpClientFactory : IDisposable
{
    private readonly HttpClient _anonymousHttpClient = new(CreatePublicHttpHandler());

    private static SocketsHttpHandler CreatePublicHttpHandler() => new()
    {
        AllowAutoRedirect = false,
        UseProxy = false,
        UseCookies = false,
        ConnectTimeout = TimeSpan.FromSeconds(15),
        PooledConnectionLifetime = TimeSpan.FromMinutes(2),
        MaxResponseHeadersLength = 64,
        ConnectCallback = ConnectToPublicAddressAsync
    };

    public async Task<McpClient> CreateAsync(Uri endpoint, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(endpoint);
        if (!endpoint.IsAbsoluteUri || endpoint.Scheme != Uri.UriSchemeHttps ||
            endpoint.Port != 443 || string.IsNullOrEmpty(endpoint.Host) ||
            !string.IsNullOrEmpty(endpoint.UserInfo) || !string.IsNullOrEmpty(endpoint.Fragment) ||
            endpoint.IsLoopback)
            throw new ArgumentException("A public HTTPS MCP endpoint on port 443 is required.", nameof(endpoint));

        ValidatePublicAddress(endpoint);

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

        ValidatePublicAddress(connection.Endpoint);

        cancellationToken.ThrowIfCancellationRequested();
        var http = new HttpClient(new McpAuthenticationHandler(
            connection, credentialProvider, CreatePublicHttpHandler()));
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

    private static void ValidatePublicAddress(Uri endpoint)
    {
        if (IPAddress.TryParse(endpoint.IdnHost.Trim('[', ']'), out var address) && !IsPublicAddress(address))
            throw new UnauthorizedAccessException("Non-public MCP addresses are prohibited.");
    }

    // Resolve and connect to vetted IPs directly to prevent DNS rebinding.
    private static async ValueTask<Stream> ConnectToPublicAddressAsync(SocketsHttpConnectionContext context, CancellationToken token)
    {
        if (context.DnsEndPoint.Port != 443 || context.InitialRequestMessage.RequestUri?.Scheme != Uri.UriSchemeHttps)
            throw new UnauthorizedAccessException("Only HTTPS outbound connections on port 443 are permitted.");
        var addresses = await Dns.GetHostAddressesAsync(context.DnsEndPoint.Host, token);
        if (addresses.Length == 0 || addresses.Any(a => !IsPublicAddress(a)))
            throw new UnauthorizedAccessException("MCP host must resolve exclusively to public addresses.");

        SocketException? lastError = null;
        foreach (var address in addresses)
        {
            var socket = new Socket(address.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
            try
            {
                await socket.ConnectAsync(new IPEndPoint(address, context.DnsEndPoint.Port), token);
                return new NetworkStream(socket, ownsSocket: true);
            }
            catch (SocketException ex)
            {
                socket.Dispose();
                lastError = ex;
            }
            catch
            {
                socket.Dispose();
                throw;
            }
        }
        throw new HttpRequestException("Could not connect to MCP host.", lastError);
    }

    private static bool IsPublicAddress(IPAddress address)
    {
        if (address.IsIPv4MappedToIPv6)
            address = address.MapToIPv4();

        var b = address.GetAddressBytes();
        if (address.AddressFamily == AddressFamily.InterNetwork)
            return !(b[0] is 0 or 10 or 127 || b[0] >= 224 ||
                (b[0] == 100 && b[1] is >= 64 and <= 127) ||
                (b[0] == 169 && b[1] == 254) ||
                (b[0] == 172 && b[1] is >= 16 and <= 31) ||
                (b[0] == 192 && (b[1] == 168 || b[1] == 0 || (b[1] == 88 && b[2] == 99))) ||
                (b[0] == 198 && (b[1] is 18 or 19 || (b[1] == 51 && b[2] == 100))) ||
                (b[0] == 203 && b[1] == 0 && b[2] == 113));
        // Conservatively allow global unicast only; exclude special-purpose and transition ranges.
        return address.AddressFamily == AddressFamily.InterNetworkV6 &&
            (b[0] & 0xe0) == 0x20 &&
            !(b[0] == 0x20 && (b[1] == 0x02 || (b[1] == 0x01 &&
                (b[2] < 0x20 || (b[2] == 0x0d && b[3] == 0xb8))))) &&
            !(b[0] == 0x3f && b[1] == 0xff);
    }

    public void Dispose() => _anonymousHttpClient.Dispose();
}
