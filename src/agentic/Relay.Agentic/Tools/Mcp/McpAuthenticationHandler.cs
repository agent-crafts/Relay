using Relay.Agentic.Abstractions.Tools.Mcp.Authentication;
using Relay.Agentic.Tools.Mcp.Authentication;
using Relay.Agentic.Abstractions.Tools.Mcp;

namespace Relay.Agentic.Tools.Mcp;

/// <summary>
/// Resolves credentials per request and prevents forwarding them to another endpoint.
/// The host must supply an execution-scoped credential provider.
/// </summary>
internal sealed class McpAuthenticationHandler(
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

        var credential = await credentialProvider.GetCredentialAsync(connection, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        var strategy = McpAuthenticationStrategyResolver.Resolve(credential);
        var removeApiKey = credential is ApiKeyCredential apiKey &&
            ApiKeyAuthenticationStrategy.IsAllowedHeader(apiKey.HeaderName) &&
            !request.Headers.Contains(apiKey.HeaderName);
        try
        {
            strategy.Apply(request, credential);
            return await base.SendAsync(request, cancellationToken);
        }
        finally
        {
            request.Headers.Authorization = null;
            if (removeApiKey && credential is ApiKeyCredential appliedKey)
                request.Headers.Remove(appliedKey.HeaderName);
        }
    }
}
