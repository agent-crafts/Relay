using YuMes.Agentic.Mcp.Authentication;
using YuMes.Agentic.Abstractions.Mcp.Authentication;

namespace YuMes.Agentic.Mcp.Authentication.Strategies;

/// <summary>Applies API key authentication to outgoing MCP requests.</summary>
internal sealed class ApiKeyAuthenticationStrategy : IMcpAuthenticationStrategy
{
    private const int MaxApiKeyLength = 8192;

    public string Apply(HttpRequestMessage request, McpCredential credential)
    {
        if (credential is not ApiKeyCredential apiKey ||
            !IsValidCredential(apiKey) ||
            request.Headers.Contains(apiKey.HeaderName))
        {
            throw new UnauthorizedAccessException("MCP API key credential is unavailable or invalid.");
        }

        request.Headers.Add(apiKey.HeaderName, apiKey.Key);
        return apiKey.HeaderName;
    }

    internal static bool IsAllowedHeader(string name) => ApiKeyHeaderPolicy.IsAllowed(name);

    private static bool IsValidCredential(ApiKeyCredential credential) =>
        ApiKeyHeaderPolicy.IsAllowed(credential.HeaderName) &&
        !string.IsNullOrWhiteSpace(credential.Key) &&
        credential.Key.Length <= MaxApiKeyLength &&
        credential.Key.All(IsValidKeyCharacter);

    private static bool IsValidKeyCharacter(char character) =>
        character is >= ' ' and <= '~';
}
