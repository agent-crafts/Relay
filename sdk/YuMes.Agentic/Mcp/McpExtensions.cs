using YuMes.Agentic.Mcp.Authentication;
using YuMes.Agentic.Mcp.Authentication.Strategies;
using YuMes.Agentic.Mcp.Clients;
using YuMes.Agentic.Mcp.Tools;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using YuMes.Agentic.Tools;

namespace YuMes.Agentic.Mcp;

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
