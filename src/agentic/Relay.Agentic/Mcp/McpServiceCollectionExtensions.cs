using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Relay.Agentic.Abstractions.Mcp;
using Relay.Agentic.Tools;
using Relay.Agentic.Tools.Mcp;

namespace Relay.Agentic.Mcp;

/// <summary>Registers MCP infrastructure and the run-scoped tool factory.</summary>
internal static class McpServiceCollectionExtensions
{
    internal static void AddMcpTools(this IServiceCollection services)
    {
        services.TryAddSingleton<McpClientFactory>();
        services.TryAddScoped<McpClientScope>();
        services.TryAddScoped<IMcpToolDiscovery, McpToolDiscovery>();
        services.TryAddEnumerable(ServiceDescriptor.Scoped<IToolFactory, McpToolFactory>());
    }
}
