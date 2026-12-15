using Relay.Agentic.Abstractions.Mcp.Authentication;

namespace Relay.Agentic.Tools.Mcp.Authentication;

/// <summary>Resolves the authentication strategy for a credential type.</summary>
internal static class McpAuthenticationStrategyResolver
{
    private static readonly IMcpAuthenticationStrategy[] Strategies =
    [
        new BearerAuthenticationStrategy(),
        new BasicAuthenticationStrategy(),
        new ApiKeyAuthenticationStrategy()
    ];

    public static IMcpAuthenticationStrategy Resolve(McpCredential credential) =>
        Strategies.SingleOrDefault(strategy => strategy.Supports(credential))
        ?? throw new UnauthorizedAccessException("Unsupported MCP credential type.");
}
