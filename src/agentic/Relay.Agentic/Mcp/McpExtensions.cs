using Relay.Agentic.Mcp.Authentication;
using Relay.Agentic.Mcp.Authentication.Strategies;
using Relay.Agentic.Mcp.Clients;
using Relay.Agentic.Mcp.Tools;
using Relay.Agentic.Abstractions.Mcp.Authentication;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Relay.Agentic.Abstractions.Mcp;
using Relay.Agentic.Tools;

namespace Relay.Agentic.Mcp;

/// <summary>Registers the services required for MCP integration.</summary>
internal static class McpExtensions
{
    internal static void AddMcp(this IServiceCollection services)
    {
        services.TryAddKeyedSingleton<IMcpAuthenticationStrategy, BearerAuthenticationStrategy>(typeof(BearerCredential));
        services.TryAddKeyedSingleton<IMcpAuthenticationStrategy, BasicAuthenticationStrategy>(typeof(BasicCredential));
        services.TryAddKeyedSingleton<IMcpAuthenticationStrategy, ApiKeyAuthenticationStrategy>(typeof(ApiKeyCredential));
        services.TryAddSingleton<McpAuthenticationStrategyFactory>();
        services.TryAddSingleton<McpClientFactory>();
        services.TryAddScoped<McpClientScope>();
        services.TryAddScoped<IMcpToolDiscovery, McpToolDiscovery>();
        services.TryAddEnumerable(ServiceDescriptor.Scoped<IToolFactory, McpToolFactory>());
    }
}
