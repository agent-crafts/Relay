using System.Net;
using System.Net.Sockets;

namespace YuMes.Agentic.Mcp.Transport;

/// <summary>Creates HTTP handlers restricted to public HTTPS connections.</summary>
internal static class McpHttpHandlerFactory
{
    /// <summary>Creates a handler restricted to public HTTPS connections.</summary>
    internal static SocketsHttpHandler Create() => new()
    {
        AllowAutoRedirect = false,
        UseProxy = false,
        UseCookies = false,
        ConnectTimeout = TimeSpan.FromSeconds(15),
        PooledConnectionLifetime = TimeSpan.FromMinutes(2),
        MaxResponseHeadersLength = 64,
        ConnectCallback = ConnectToPublicAddressAsync
    };

    /// <summary>Rejects non-public IP literals before opening a connection.</summary>
    internal static void ValidatePublicAddress(Uri endpoint)
    {
        if (IPAddress.TryParse(endpoint.IdnHost.Trim('[', ']'), out var address) && !IsPublicAddress(address))
            throw new UnauthorizedAccessException("Non-public MCP addresses are prohibited.");
    }

    // Resolve and connect to vetted IPs directly to prevent DNS rebinding.
    private static async ValueTask<Stream> ConnectToPublicAddressAsync(SocketsHttpConnectionContext context,
        CancellationToken cancellationToken)
    {
        if (context.DnsEndPoint.Port != 443 || context.InitialRequestMessage.RequestUri?.Scheme != Uri.UriSchemeHttps)
            throw new UnauthorizedAccessException("Only HTTPS outbound connections on port 443 are permitted.");

        var resolvedAddresses = await Dns.GetHostAddressesAsync(context.DnsEndPoint.Host, cancellationToken);
        if (resolvedAddresses.Length == 0 || resolvedAddresses.Any(address => !IsPublicAddress(address)))
            throw new UnauthorizedAccessException("MCP host must resolve exclusively to public addresses.");

        SocketException? lastConnectionError = null;
        foreach (var address in resolvedAddresses)
        {
            var socket = new Socket(address.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
            try
            {
                await socket.ConnectAsync(new IPEndPoint(address, context.DnsEndPoint.Port), cancellationToken);
                return new NetworkStream(socket, ownsSocket: true);
            }
            catch (SocketException ex)
            {
                socket.Dispose();
                lastConnectionError = ex;
            }
            catch
            {
                socket.Dispose();
                throw;
            }
        }
        throw new HttpRequestException("Could not connect to MCP host.", lastConnectionError);
    }

    private static bool IsPublicAddress(IPAddress address)
    {
        if (address.IsIPv4MappedToIPv6)
            address = address.MapToIPv4();

        var addressBytes = address.GetAddressBytes();

        return address.AddressFamily switch
        {
            AddressFamily.InterNetwork => IsPublicIPv4Address(addressBytes),
            AddressFamily.InterNetworkV6 => IsPublicIPv6Address(addressBytes),
            _ => false
        };
    }

    private static bool IsPublicIPv4Address(byte[] addressBytes)
    {
        var firstOctet = addressBytes[0];
        var secondOctet = addressBytes[1];
        var thirdOctet = addressBytes[2];

        // Unspecified, private, loopback, multicast and reserved ranges.
        if (firstOctet is 0 or 10 or 127 || firstOctet >= 224)
            return false;

        // Shared carrier-grade NAT, link-local and private networks.
        if ((firstOctet == 100 && secondOctet is >= 64 and <= 127) ||
            (firstOctet == 169 && secondOctet == 254) ||
            (firstOctet == 172 && secondOctet is >= 16 and <= 31))
            return false;

        // Private networks, IETF protocol assignments,
        // and deprecated 6to4 anycast addresses.
        if (firstOctet == 192 &&
            (secondOctet == 168 || secondOctet == 0 ||
                (secondOctet == 88 && thirdOctet == 99)))
            return false;

        // Benchmarking and documentation ranges.
        if (firstOctet == 198 &&
            (secondOctet is 18 or 19 || (secondOctet == 51 && thirdOctet == 100)))
            return false;

        return !(firstOctet == 203 && secondOctet == 0 && thirdOctet == 113);
    }

    private static bool IsPublicIPv6Address(byte[] addressBytes)
    {
        // Conservatively allow global unicast only (2000::/3).
        if ((addressBytes[0] & 0xe0) != 0x20)
            return false;

        // Exclude transition, special-purpose and documentation ranges.
        if (addressBytes[0] == 0x20 &&
            (addressBytes[1] == 0x02 ||
                (addressBytes[1] == 0x01 &&
                    (addressBytes[2] < 0x20 ||
                        (addressBytes[2] == 0x0d && addressBytes[3] == 0xb8)))))
            return false;

        // Preserve the existing exclusion for the 3fff::/16 range.
        return !(addressBytes[0] == 0x3f && addressBytes[1] == 0xff);
    }
}
