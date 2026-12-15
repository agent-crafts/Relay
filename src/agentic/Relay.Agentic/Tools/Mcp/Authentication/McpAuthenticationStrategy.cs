using System.Net.Http.Headers;
using Relay.Agentic.Abstractions.Tools.Mcp.Authentication;

namespace Relay.Agentic.Tools.Mcp.Authentication;

internal interface IMcpAuthenticationStrategy
{
    bool Supports(McpCredential credential);
    string Apply(HttpRequestMessage request, McpCredential credential);
}

internal sealed class BearerAuthenticationStrategy : IMcpAuthenticationStrategy
{
    public bool Supports(McpCredential credential) => credential is BearerCredential;

    public string Apply(HttpRequestMessage request, McpCredential credential)
    {
        if (credential is not BearerCredential bearer ||
            string.IsNullOrWhiteSpace(bearer.Token) ||
            bearer.Token.Any(c => !(char.IsAsciiLetterOrDigit(c) || c is '-' or '.' or '_' or '~' or '+' or '/' or '=')))
            throw new UnauthorizedAccessException("MCP bearer credential is unavailable or invalid.");

        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearer.Token);
        return "Authorization";
    }
}

internal static class McpAuthenticationStrategyResolver
{
    private static readonly IMcpAuthenticationStrategy[] Strategies = [new BearerAuthenticationStrategy(), new BasicAuthenticationStrategy(), new ApiKeyAuthenticationStrategy()];

    public static IMcpAuthenticationStrategy Resolve(McpCredential credential) =>
        Strategies.SingleOrDefault(strategy => strategy.Supports(credential))
        ?? throw new UnauthorizedAccessException("Unsupported MCP credential type.");
}
