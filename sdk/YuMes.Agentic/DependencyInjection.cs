using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using YuMes.Agentic.Abstractions.Core;
using YuMes.Agentic.Abstractions.Tools;
using YuMes.Agentic.Core;
using YuMes.Agentic.Abstractions.Middleware;
using YuMes.Agentic.Middleware.ToolInvocationBudget;
using YuMes.Agentic.Providers;
using YuMes.Agentic.Mcp;
using YuMes.Agentic.Tools;

namespace YuMes.Agentic;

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
        services.TryAddEnumerable(ServiceDescriptor.Scoped<IToolMiddleware, ToolInvocationBudgetMiddleware>());
        services.TryAddScoped<ToolFactory>();
        services.TryAddEnumerable(ServiceDescriptor.Scoped<IToolFactory, FunctionFactory>());
        services.AddMcp();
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
