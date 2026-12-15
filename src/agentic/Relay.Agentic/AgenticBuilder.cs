using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Relay.Agentic.Abstractions.Middleware;
using Relay.Agentic.Models;
using Relay.Agentic.Providers.OpenAI;
using Relay.Agentic.Tools.Execution.Middleware;

namespace Relay.Agentic;

/// <summary>Configures model providers, runtime behavior and middleware.</summary>
public sealed class AgenticBuilder
{
    private readonly IServiceCollection _services;
    private readonly AgentRuntimeOptions _runtime;
    private readonly MiddlewareOptions _middleware = new();
    private int _budgetLimit;

    internal AgenticBuilder(IServiceCollection services, AgentRuntimeOptions runtime)
    {
        _services = services;
        _runtime = runtime;
    }

    /// <summary>Registers OpenAI as the model provider.</summary>
    public AgenticBuilder UseOpenAI(string? apiKey, string? defaultModel = null)
    {
        var options = new OpenAIOptions(apiKey, defaultModel);
        _services.TryAddSingleton<IChatClientFactory>(_ =>
            new OpenAIChatClientFactory(options.ApiKey, options.DefaultModel));
        return this;
    }

    /// <summary>Configures execution timeout and lifecycle logging.</summary>
    public AgenticBuilder ConfigureRuntime(Action<AgentRuntimeOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);
        configure(_runtime);
        return this;
    }

    /// <summary>Sets the cooperative execution deadline.</summary>
    public AgenticBuilder UseRunTimeout(TimeSpan timeout) =>
        ConfigureRuntime(options => options.RunTimeout = timeout);

    /// <summary>Enables the per-run tool invocation budget.</summary>
    public AgenticBuilder UseExecutionBudget(Action<ExecutionBudgetOptions>? configure = null)
    {
        var budget = new ExecutionBudgetOptions();
        configure?.Invoke(budget);
        if (budget.MaxToolInvocations <= 0)
            throw new ArgumentOutOfRangeException(nameof(budget.MaxToolInvocations));

        _budgetLimit = budget.MaxToolInvocations;
        if (_middleware.TryRegister(typeof(ExecutionBudgetMiddleware)))
            _services.AddScoped<IToolMiddleware>(_ => new ExecutionBudgetMiddleware(_budgetLimit));
        return this;
    }

    /// <summary>Registers scoped tool middleware in pipeline order.</summary>
    public AgenticBuilder UseMiddleware<TMiddleware>() where TMiddleware : class, IToolMiddleware
    {
        if (_middleware.TryRegister(typeof(TMiddleware)))
            _services.AddScoped<IToolMiddleware, TMiddleware>();
        return this;
    }
}
