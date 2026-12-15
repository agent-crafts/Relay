using Relay.Agentic.Abstractions.Middleware;
using Relay.Agentic.Abstractions.Tools;
using Relay.Agentic.Tools.Execution.Middleware;

namespace Relay.Agentic;

/// <summary>Configures the AI provider, run timeout, logging and tool middleware.</summary>
public sealed class AgenticOptions
{
    internal string? ApiKey { get; private set; }
    internal string? DefaultModel { get; private set; }
    internal bool OpenAIConfigured { get; private set; }
    internal TimeSpan RunTimeout { get; private set; } = TimeSpan.FromMinutes(2);
    internal int ExecutionBudgetLimit { get; private set; }
    internal List<Type> MiddlewareTypes { get; } = [];

    /// <summary>Enables agent runner lifecycle logging. Disabled by default.</summary>
    public bool EnableLogging { get; set; }

    /// <summary>Configures OpenAI as the model provider.</summary>
    /// <param name="apiKey">API key required for model execution.</param>
    /// <param name="defaultModel">Default model when an agent does not specify one.</param>
    public void UseOpenAI(string? apiKey, string? defaultModel = null)
    {
        ApiKey = apiKey;
        DefaultModel = defaultModel;
        OpenAIConfigured = true;
    }

    /// <summary>Sets the cooperative run deadline. Defaults to two minutes.</summary>
    /// <param name="timeout">Positive duration covering tool resolution and agent execution.</param>
    /// <exception cref="ArgumentOutOfRangeException">The duration is outside the supported timer range.</exception>
    public void UseRunTimeout(TimeSpan timeout)
    {
        if (timeout <= TimeSpan.Zero || timeout.TotalMilliseconds > uint.MaxValue - 1)
            throw new ArgumentOutOfRangeException(nameof(timeout));

        RunTimeout = timeout;
    }

    /// <summary>Enables the optional tool invocation budget. Defaults to 10 attempts per run.</summary>
    /// <param name="configure">Optional configuration of the maximum invocation count.</param>
    /// <remarks>Counts tool attempts, not seconds or tokens. Exceeding the limit requests run cancellation.</remarks>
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

    /// <summary>Registers custom tool middleware with a separate scoped instance per agent run.</summary>
    /// <typeparam name="TMiddleware">Framework-independent middleware implementation.</typeparam>
    /// <remarks>Register in the desired pipeline order. Duplicate types are ignored within this options instance.</remarks>
    public void UseMiddleware<TMiddleware>() where TMiddleware : class, IToolMiddleware
    {
        if (!MiddlewareTypes.Contains(typeof(TMiddleware)))
            MiddlewareTypes.Add(typeof(TMiddleware));
    }
}
