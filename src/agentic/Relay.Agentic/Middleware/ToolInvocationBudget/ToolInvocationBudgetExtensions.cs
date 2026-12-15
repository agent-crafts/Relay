using Microsoft.Extensions.DependencyInjection;
using Relay.Agentic.Abstractions.Middleware;
using Relay.Agentic.Middleware.ToolInvocationBudget;

namespace Relay.Agentic;

/// <summary>Provides configuration extensions for the per-run tool invocation budget.</summary>
public static class ToolInvocationBudgetExtensions
{
    /// <summary>Enables a tool invocation budget with a default limit of ten attempts.</summary>
    /// <remarks>Repeated configuration updates the limit without adding another middleware registration.</remarks>
    public static AgentOptions UseExecutionBudget(
        this AgentOptions options,
        Action<ToolInvocationBudgetOptions>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(options);

        var budget = new ToolInvocationBudgetOptions();
        configure?.Invoke(budget);

        if (budget.MaxToolInvocations <= 0)
            throw new ArgumentOutOfRangeException(nameof(budget.MaxToolInvocations));

        RegisterBudget(options.Services, budget);

        return options;
    }

    private static void RegisterBudget(
        IServiceCollection services,
        ToolInvocationBudgetOptions budget)
    {
        var registration = services.FirstOrDefault(
            service => service.ServiceType == typeof(ToolInvocationBudgetOptions));

        if (registration?.ImplementationInstance is ToolInvocationBudgetOptions registeredBudget)
        {
            registeredBudget.MaxToolInvocations = budget.MaxToolInvocations;
            return;
        }

        services.AddSingleton(budget);

        // Each run receives its own middleware instance and invocation counter.
        services.AddScoped<IToolMiddleware>(provider =>
        {
            var configuredBudget = provider.GetRequiredService<ToolInvocationBudgetOptions>();
            return new ToolInvocationBudgetMiddleware(configuredBudget.MaxToolInvocations);
        });
    }
}
