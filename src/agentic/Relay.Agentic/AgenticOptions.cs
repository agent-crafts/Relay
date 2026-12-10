using Relay.Agentic.Tools.Execution.Middleware;
using Relay.Agentic.Abstractions.Tools;

namespace Relay.Agentic;

public sealed class AgenticOptions
{
    internal List<Type> MiddlewareTypes { get; } = [];

    public void UseMiddleware<TMiddleware>() where TMiddleware : class, IToolMiddleware
    {
        if (!MiddlewareTypes.Contains(typeof(TMiddleware)))
            MiddlewareTypes.Add(typeof(TMiddleware));
    }

    internal int ExecutionBudgetLimit { get; private set; }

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

    public void UseRunTimeout(TimeSpan timeout)
    {
        if (timeout <= TimeSpan.Zero || timeout.TotalMilliseconds > uint.MaxValue - 1)
            throw new ArgumentOutOfRangeException(nameof(timeout));
        RunTimeout = timeout;
    }

    internal string? ApiKey { get; private set; }
    internal string? DefaultModel { get; private set; }
    internal bool OpenAIConfigured { get; private set; }

    public void UseOpenAI(string? apiKey, string? defaultModel = null)
    {
        ApiKey = apiKey;
        DefaultModel = defaultModel;
        OpenAIConfigured = true;
    }
}
