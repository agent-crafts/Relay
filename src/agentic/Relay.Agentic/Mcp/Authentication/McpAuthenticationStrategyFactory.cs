using Microsoft.Extensions.DependencyInjection;
using Relay.Agentic.Abstractions.Mcp.Authentication;

namespace Relay.Agentic.Tools.Mcp.Authentication;

/// <summary>Creates the authentication strategy for a credential type.</summary>
internal sealed class McpAuthenticationStrategyFactory(IServiceProvider serviceProvider)
{
    public IMcpAuthenticationStrategy Create(McpCredential credential) =>
        (credential is null ? null : serviceProvider.GetKeyedService<IMcpAuthenticationStrategy>(credential.GetType()))
        ?? throw new UnauthorizedAccessException("Unsupported MCP credential type.");
}
