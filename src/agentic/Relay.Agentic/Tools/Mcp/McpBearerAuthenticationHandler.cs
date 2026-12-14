using System.Net.Http.Headers;
using Relay.Agentic.Abstractions.Tools.Mcp;

namespace Relay.Agentic.Tools.Mcp;

/// <summary>
/// Resolves credentials per request and prevents forwarding them to another endpoint.
/// The host must supply an execution-scoped credential provider.
/// </summary>
internal sealed class McpBearerAuthenticationHandler(
    McpConnectionDefinition connection,
    IMcpCredentialProvider credentialProvider,
    HttpMessageHandler innerHandler) : DelegatingHandler(innerHandler)
{
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (!connection.RequiresAuthentication ||
            request.RequestUri is not { IsAbsoluteUri: true } target ||
            !string.Equals(target.AbsoluteUri, connection.Endpoint.AbsoluteUri, StringComparison.Ordinal) ||
            request.Headers.Authorization is not null)
            throw new UnauthorizedAccessException("MCP credential destination is not authorized.");

        var token = await credentialProvider.GetBearerTokenAsync(connection, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(token) ||
            token.Any(c => !(char.IsAsciiLetterOrDigit(c) || c is '-' or '.' or '_' or '~' or '+' or '/' or '=')))
            throw new UnauthorizedAccessException("MCP bearer credential is unavailable or invalid.");

        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        try
        {
            return await base.SendAsync(request, cancellationToken);
        }
        finally
        {
            request.Headers.Authorization = null;
        }
    }
}
