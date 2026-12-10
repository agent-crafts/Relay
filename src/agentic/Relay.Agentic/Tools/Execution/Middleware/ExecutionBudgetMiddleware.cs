using Relay.Agentic.Abstractions.Tools;
using Relay.Agentic.Tools.Execution.Policies.ExecutionBudget;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Relay.Agentic.Tools.Execution.Middleware;

internal sealed class ExecutionBudgetMiddleware(
    IToolPolicy<ExecutionBudgetContext, bool> policy,
    int maxInvocations,
    CancellationTokenSource deadline)
{
    private int _invocationCount;
    private int _exceeded;

    public bool IsExceeded => Volatile.Read(ref _exceeded) != 0;

    public async ValueTask<object?> InvokeAsync(
        AIAgent agent,
        FunctionInvocationContext context,
        Func<FunctionInvocationContext, CancellationToken, ValueTask<object?>> next,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        deadline.Token.ThrowIfCancellationRequested();

        var attempt = Interlocked.Increment(ref _invocationCount);
        if (attempt > maxInvocations ||
            !await policy.EvaluateAsync(new ExecutionBudgetContext(attempt, maxInvocations), cancellationToken))
        {
            Interlocked.Exchange(ref _exceeded, 1);
            deadline.Cancel();
            throw new InvalidOperationException($"Agent tool invocation budget exceeded ({maxInvocations} calls maximum).");
        }

        deadline.Token.ThrowIfCancellationRequested();
        cancellationToken.ThrowIfCancellationRequested();
        return await next(context, cancellationToken);
    }
}
