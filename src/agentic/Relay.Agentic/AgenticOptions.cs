using Relay.Agentic.Tools.Execution.Middleware;
using Relay.Agentic.Abstractions.Tools;

namespace Relay.Agentic;

/// <summary>Configures the AI provider, run deadline and optional tool middleware.</summary>
public sealed class AgenticOptions
{
    internal List<Type> MiddlewareTypes { get; } = [];

    /// <summary>Registers custom tool middleware, with a separate scoped instance per agent run.</summary>
    /// <typeparam name="TMiddleware">Implementation of the framework-independent middleware contract.</typeparam>
    /// <remarks>Register in the desired pipeline order. Duplicate registrations of the same type within this options instance are ignored.</remarks>
    public void UseMiddleware<TMiddleware>() where TMiddleware : class, IToolMiddleware
    {
        if (!MiddlewareTypes.Contains(typeof(TMiddleware)))
            MiddlewareTypes.Add(typeof(TMiddleware));
    }

    internal int ExecutionBudgetLimit { get; private set; }

    /// <summary>Enables the built-in tool invocation budget, defaulting to 10 attempts per agent run.</summary>
    /// <param name="configure">Optional configuration of the maximum invocation count.</param>
    /// <remarks>Counts tool invocation attempts, not seconds, tokens or model calls. Exceeding the limit requests cancellation of the run. Omit this method to leave the built-in budget disabled.</remarks>
    /// <exception cref="ArgumentOutOfRangeException">The configured limit is not positive.</exception>
    public void UseExecutionBudget(Action<ExecutionBudgetOptions>? configure = null)
    {
        var budget = new ExecutionBudgetOptions();
        configure?.Invoke(budget);
        if (budget.MaxToolInvocations <= 0)
            throw new ArgumentOutOfRangeException(nameof(budget.MaxToolInvocations));

        ExecutionBudgetLimit = budget.MaxToolInvocations;
        UseMiddleware<ExecutionBudgetMiddleware>();
    }

    internal TimeSpan RunTimeout { get; private set; } = TimeSpan.FromMinutes(2);

    /// <summary>Sets the cooperative deadline for an agent run. Defaults to two minutes.</summary>
    /// <param name="timeout">Positive duration covering tool resolution and agent execution.</param>
    /// <exception cref="ArgumentOutOfRangeException">The duration is nonpositive or exceeds the supported timer range.</exception>
    public void UseRunTimeout(TimeSpan timeout)
    {
        if (timeout <= TimeSpan.Zero || timeout.TotalMilliseconds > uint.MaxValue - 1)
            throw new ArgumentOutOfRangeException(nameof(timeout));
        RunTimeout = timeout;
    }

    internal string? ApiKey { get; private set; }
    internal string? DefaultModel { get; private set; }
    internal bool OpenAIConfigured { get; private set; }

    /// <summary>Configures OpenAI as the model provider.</summary>
    /// <param name="apiKey">OpenAI API key; credentials are required when executing a model request.</param>
    /// <param name="defaultModel">Optional default model identifier for agents without an explicit model.</param>
    public void UseOpenAI(string? apiKey, string? defaultModel = null)
    {
        ApiKey = apiKey;
        DefaultModel = defaultModel;
        OpenAIConfigured = true;
    }
}
