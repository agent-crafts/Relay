using Relay.Agentic.Abstractions.Tools.Mcp.Authentication;

namespace Relay.Agentic.Tools.Mcp.Authentication;

internal sealed class ApiKeyAuthenticationStrategy : IMcpAuthenticationStrategy
{
    public bool Supports(McpCredential credential) => credential is ApiKeyCredential;

    public string Apply(HttpRequestMessage request, McpCredential credential)
    {
        if (credential is not ApiKeyCredential apiKey ||
            !IsAllowedHeader(apiKey.HeaderName) ||
            string.IsNullOrWhiteSpace(apiKey.Key) ||
            apiKey.Key.Length > 8192 ||
            apiKey.Key.Any(c => c < 32 || c > 126) ||
            request.Headers.Contains(apiKey.HeaderName))
            throw new UnauthorizedAccessException("MCP API key credential is unavailable or invalid.");

        request.Headers.Add(apiKey.HeaderName, apiKey.Key);
        return apiKey.HeaderName;
    }

    internal static bool IsAllowedHeader(string name) =>
        !string.IsNullOrEmpty(name) && name.Length <= 128 &&
        (name.StartsWith("X-", StringComparison.OrdinalIgnoreCase) ||
         name.Equals("Api-Key", StringComparison.OrdinalIgnoreCase)) &&
        name.All(c => char.IsAsciiLetterOrDigit(c) || c == '-') &&
        !name.StartsWith("X-Forwarded-", StringComparison.OrdinalIgnoreCase) &&
        !name.Equals("X-Real-IP", StringComparison.OrdinalIgnoreCase) &&
        !name.Equals("X-HTTP-Method-Override", StringComparison.OrdinalIgnoreCase);
}
