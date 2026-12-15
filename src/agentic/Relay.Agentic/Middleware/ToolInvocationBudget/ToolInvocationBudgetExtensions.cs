using Microsoft.Extensions.DependencyInjection;
using Relay.Agentic.Abstractions.Middleware;
using Relay.Agentic.Middleware.ToolInvocationBudget;

namespace Relay.Agentic;

/// <summary>Configures the optional tool invocation budget.</summary>
public static class ToolInvocationBudgetExtensions
{
    /// <summary>Enables a scoped tool invocation budget, defaulting to ten attempts.</summary>
    public static AgentOptions UseExecutionBudget(this AgentOptions options,
        Action<ToolInvocationBudgetOptions>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(options);
        var budget = new ToolInvocationBudgetOptions();
        configure?.Invoke(budget);
        if (budget.MaxToolInvocations <= 0)
            throw new ArgumentOutOfRangeException(nameof(budget.MaxToolInvocations));

        var services = options.Services;
        var existing = services.FirstOrDefault(s => s.ServiceType == typeof(ToolInvocationBudgetOptions));
        if (existing?.ImplementationInstance is ToolInvocationBudgetOptions registered)
        {
            registered.MaxToolInvocations = budget.MaxToolInvocations;
        }
        else
        {
            services.AddSingleton(budget);
            services.AddScoped<IToolMiddleware>(sp =>
                new ToolInvocationBudgetMiddleware(sp.GetRequiredService<ToolInvocationBudgetOptions>().MaxToolInvocations));
        }

        return options;
    }
}
