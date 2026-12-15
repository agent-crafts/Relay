using Relay.Agentic.Abstractions.Tools.Mcp.Authentication;
using Relay.Domain.Enums;

namespace Relay.Application.Tools.Mcp.Helpers;

internal static class McpCredentialValidation
{
    public static bool IsValid(McpAuthenticationType type, McpCredential? credential, DateTimeOffset? expiresAtUtc) =>
        !(expiresAtUtc <= DateTimeOffset.UtcNow) && ((type, credential) switch
        {
            (McpAuthenticationType.BearerToken, BearerCredential bearer) =>
                McpBearerTokenValidation.IsValid(bearer.Token, expiresAtUtc),
            (McpAuthenticationType.Basic, BasicCredential basic) =>
                !string.IsNullOrWhiteSpace(basic.Username) && basic.Username.Length <= 1024 &&
                !basic.Username.Contains(':') && !basic.Username.Any(char.IsControl) &&
                !string.IsNullOrEmpty(basic.Password) && basic.Password.Length <= 8192 &&
                !basic.Password.Any(char.IsControl),
            (McpAuthenticationType.ApiKey, ApiKeyCredential key) =>
                !string.IsNullOrWhiteSpace(key.HeaderName) && key.HeaderName.Length <= 128 &&
                !string.IsNullOrWhiteSpace(key.Key) && key.Key.Length <= 8192 &&
                key.Key.All(c => c >= 32 && c <= 126),
            _ => false
        });
}
