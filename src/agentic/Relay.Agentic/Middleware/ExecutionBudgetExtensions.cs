using Microsoft.Extensions.DependencyInjection;
using Relay.Agentic.Abstractions.Middleware;
using Relay.Agentic.Tools.Execution.Middleware;

namespace Relay.Agentic;

/// <summary>Configures the optional tool invocation budget.</summary>
public static class ExecutionBudgetExtensions
{
    /// <summary>Enables a scoped tool invocation budget, defaulting to ten attempts.</summary>
    public static AgentOptions UseExecutionBudget(this AgentOptions options,
        Action<ExecutionBudgetOptions>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(options);
        var budget = new ExecutionBudgetOptions();
        configure?.Invoke(budget);
        if (budget.MaxToolInvocations <= 0)
            throw new ArgumentOutOfRangeException(nameof(budget.MaxToolInvocations));

        var services = options.Services;
        var existing = services.FirstOrDefault(s => s.ServiceType == typeof(ExecutionBudgetOptions));
        if (existing?.ImplementationInstance is ExecutionBudgetOptions registered)
        {
            registered.MaxToolInvocations = budget.MaxToolInvocations;
        }
        else
        {
            services.AddSingleton(budget);
            services.AddScoped<IToolMiddleware>(sp =>
                new ExecutionBudgetMiddleware(sp.GetRequiredService<ExecutionBudgetOptions>().MaxToolInvocations));
        }

        return options;
    }
}
