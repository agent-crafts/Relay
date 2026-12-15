using System.Net.Http.Headers;
using Relay.Agentic.Abstractions.Mcp.Authentication;

namespace Relay.Agentic.Tools.Mcp.Authentication;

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
