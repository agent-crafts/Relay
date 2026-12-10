using Relay.Agentic.Tools.Execution.Policies.ExecutionBudget;
using Relay.Agentic.Tools.Execution.Policies.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Relay.Agentic.Abstractions.Runtime;
using Relay.Agentic.Abstractions.Tools.Mcp;
using Relay.Agentic.Tools.Mcp;
using Relay.Agentic.Tools;
using Relay.Agentic.Abstractions.Tools;
using Relay.Agentic.Models;
using Relay.Agentic.Providers.OpenAI;
using Relay.Agentic.Runtime;

namespace Relay.Agentic;

public static class DependencyInjection
{
    public static IServiceCollection AddAgenticAI(
        this IServiceCollection services,
        Action<AgenticOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configure);

        var options = new AgenticOptions();
        configure(options);

        if (!options.OpenAIConfigured)
            throw new InvalidOperationException("Configure an AI provider using UseOpenAI.");

        var apiKey = options.ApiKey;
        var defaultModel = options.DefaultModel;

        services.TryAddSingleton<IChatClientFactory>(_ => new OpenAIChatClientFactory(apiKey, defaultModel));
        services.TryAddSingleton<McpClientFactory>();
        services.TryAddScoped<IMcpToolDiscovery, McpToolDiscovery>();
        services.TryAddScoped<IToolSchemaProvider, ToolSchemaProvider>();
        services.TryAddSingleton<IToolPolicy<ExecutionBudgetContext, bool>, ExecutionBudgetPolicy>();
        services.TryAddSingleton<IToolPolicy<AuthorizationContext, bool>, AuthorizationPolicy>();
        services.TryAddScoped<IAgentRuntime, AgentRuntime>();

        return services;
    }
}
