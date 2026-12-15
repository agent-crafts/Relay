using Relay.Agentic.Abstractions.Mcp;
using Relay.Agentic.Abstractions.Mcp.Authentication;
using Relay.Agentic.Tools.Mcp.Authentication;

namespace Relay.Agentic.Tools.Mcp;

/// <summary>
/// Resolves credentials per request and prevents forwarding them to another endpoint.
/// The host must supply an execution-scoped credential provider.
/// </summary>
internal sealed class McpAuthenticationHandler(
    McpConnectionOptions connection,
    IMcpCredentialProvider credentialProvider,
    McpAuthenticationStrategyFactory strategyFactory,
    HttpMessageHandler innerHandler) : DelegatingHandler(innerHandler)
{
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        ValidateRequest(request);

        var credential = await credentialProvider.GetCredentialAsync(connection, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        var strategy = strategyFactory.Create(credential);
        var headerName = strategy.Apply(request, credential);
        try
        {
            return await base.SendAsync(request, cancellationToken);
        }
        finally
        {
            request.Headers.Remove(headerName);
        }
    }

    private void ValidateRequest(HttpRequestMessage request)
    {
        if (!connection.RequiresAuthentication ||
            request.RequestUri is not { IsAbsoluteUri: true } target ||
            !string.Equals(target.AbsoluteUri, connection.Endpoint.AbsoluteUri, StringComparison.Ordinal) ||
            request.Headers.Authorization is not null)
            throw new UnauthorizedAccessException("MCP credential destination is not authorized.");
    }
}
