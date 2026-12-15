using System.Text.Json;
using Relay.Agentic.Abstractions.Tools.Mcp.Authentication;
using Relay.Domain.Enums;
using Relay.Domain.Services;

namespace Relay.Application.Tools.Mcp.Helpers;

internal static class McpCredentialProtection
{
    public static string Protect(ISecretProtector protector, Guid serverId, string endpoint,
        McpAuthenticationType type, McpCredential credential)
    {
        var purpose = $"mcp:{serverId:D}:{endpoint}";
        return (type, credential) switch
        {
            (McpAuthenticationType.BearerToken, BearerCredential bearer) =>
                protector.Protect(bearer.Token, purpose),
            (McpAuthenticationType.Basic, BasicCredential basic) =>
                protector.Protect(JsonSerializer.Serialize(basic), $"{purpose}:{type}"),
            (McpAuthenticationType.ApiKey, ApiKeyCredential key) =>
                protector.Protect(JsonSerializer.Serialize(key), $"{purpose}:{type}"),
            _ => throw new ArgumentException("Invalid authentication settings.")
        };
    }
}
