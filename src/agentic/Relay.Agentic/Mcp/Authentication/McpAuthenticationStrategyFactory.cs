using Relay.Agentic.Abstractions.Mcp.Authentication;

namespace Relay.Agentic.Tools.Mcp.Authentication;

/// <summary>Creates the authentication strategy for a credential type.</summary>
internal static class McpAuthenticationStrategyFactory
{
    public static IMcpAuthenticationStrategy Create(McpCredential credential) => credential switch
    {
        BearerCredential => new BearerAuthenticationStrategy(),
        BasicCredential => new BasicAuthenticationStrategy(),
        ApiKeyCredential => new ApiKeyAuthenticationStrategy(),
        _ => throw new UnauthorizedAccessException("Unsupported MCP credential type.")
    };
}
