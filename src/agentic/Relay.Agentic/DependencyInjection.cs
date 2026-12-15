using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Relay.Agentic.Abstractions.Core;
using Relay.Agentic.Abstractions.Mcp;
using Relay.Agentic.Abstractions.Tools;
using Relay.Agentic.Core;
using Relay.Agentic.Providers;
using Relay.Agentic.Tools.Mcp;
using Relay.Agentic.Tools.Schema;

namespace Relay.Agentic;

/// <summary>Dependency injection extensions for the Relay agentic runtime.</summary>
public static class DependencyInjection
{
    /// <summary>Registers runtime services and returns the configuration options.</summary>
    public static AgentOptions AddAgenticAI(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        var existing = services.FirstOrDefault(s => s.ServiceType == typeof(AgentOptions));
        var options = existing?.ImplementationInstance as AgentOptions ?? new AgentOptions(services);
        services.TryAddSingleton(options);
        services.TryAddSingleton<McpClientFactory>();
        services.TryAddScoped<IMcpToolDiscovery, McpToolDiscovery>();
        services.TryAddScoped<IToolSchemaProvider<FunctionDefinition>, FunctionSchemaProvider>();
        services.TryAddScoped<IAgentRunner, AgentRunner>();

        return options;
    }

    /// <summary>Registers and configures the runtime using a configuration callback.</summary>
    public static IServiceCollection AddAgenticAI(
        this IServiceCollection services,
        Action<AgentOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);
        configure(services.AddAgenticAI());
        if (!services.Any(s => s.ServiceType == typeof(IChatClientFactory)))
            throw new InvalidOperationException("Configure an AI provider using UseOpenAI.");
        return services;
    }
}
