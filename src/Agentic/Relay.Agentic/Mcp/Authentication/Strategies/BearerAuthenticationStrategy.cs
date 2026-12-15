using Relay.Agentic.Mcp.Authentication;
using System.Net.Http.Headers;
using Relay.Agentic.Abstractions.Mcp.Authentication;

namespace Relay.Agentic.Mcp.Authentication.Strategies;

/// <summary>Applies Bearer token authentication to outgoing MCP requests.</summary>
internal sealed class BearerAuthenticationStrategy : IMcpAuthenticationStrategy
{
    public string Apply(HttpRequestMessage request, McpCredential credential)
    {
        if (credential is not BearerCredential bearer ||
            !IsValidToken(bearer.Token))
        {
            throw new UnauthorizedAccessException("MCP bearer credential is unavailable or invalid.");
        }

        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearer.Token);
        return "Authorization";
    }

    private static bool IsValidToken(string token) =>
        !string.IsNullOrWhiteSpace(token) &&
        token.All(IsValidTokenCharacter);

    private static bool IsValidTokenCharacter(char character) =>
        char.IsAsciiLetterOrDigit(character) ||
        character is '-' or '.' or '_' or '~' or '+' or '/' or '=';
}
