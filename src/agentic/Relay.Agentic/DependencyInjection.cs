using Relay.Agentic.Abstractions.Middleware;
using Relay.Agentic.Tools.Execution.Middleware;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Relay.Agentic.Abstractions.Core;
using Relay.Agentic.Abstractions.Mcp;
using Relay.Agentic.Tools.Mcp;
using Relay.Agentic.Tools.Schema;
using Relay.Agentic.Abstractions.Tools;
using Relay.Agentic.Models;
using Relay.Agentic.Providers.OpenAI;
using Relay.Agentic.Core;

namespace Relay.Agentic;

/// <summary>Dependency injection extensions for the Relay agentic runtime.</summary>
public static class DependencyInjection
{
    /// <summary>Registers the agent runtime, provider, tool discovery, schema services and configured middleware.</summary>
    /// <param name="services">Application service collection.</param>
    /// <param name="configure">Configuration callback; select an AI provider here.</param>
    /// <returns>The service collection for further registration.</returns>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    /// <exception cref="InvalidOperationException">No AI provider is configured.</exception>
    public static IServiceCollection AddAgenticAI(
        this IServiceCollection services,
        Action<AgentRuntimeOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configure);

        var options = new AgentRuntimeOptions();
        configure(options);

        if (!options.OpenAIConfigured)
            throw new InvalidOperationException("Configure an AI provider using UseOpenAI.");

        var apiKey = options.ApiKey;
        var defaultModel = options.DefaultModel;

        services.TryAddSingleton<IChatClientFactory>(_ => new OpenAIChatClientFactory(apiKey, defaultModel));
        services.TryAddSingleton<McpClientFactory>();
        services.TryAddScoped<IMcpToolDiscovery, McpToolDiscovery>();
        services.TryAddScoped<IToolSchemaProvider<FunctionDefinition>, FunctionSchemaProvider>();
        foreach (var middlewareType in options.MiddlewareTypes)
        {
            if (middlewareType == typeof(ExecutionBudgetMiddleware))
            {
                var limit = options.ExecutionBudgetLimit;
                services.AddScoped<IToolMiddleware>(_ => new ExecutionBudgetMiddleware(limit));
            }
            else
            {
                services.AddScoped(typeof(IToolMiddleware), middlewareType);
            }
        }

        services.TryAddSingleton(options);
        services.TryAddScoped<IAgentRunner, AgentRunner>();

        return services;
    }
}
