using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Relay.Agentic.Tools.Execution.Policies;

namespace Relay.Agentic.Tools.Execution.Middleware;

internal sealed class ExecutionBudgetMiddleware(
    ExecutionBudgetPolicy policy,
    CancellationTokenSource deadline)
{
    public ValueTask<object?> InvokeAsync(
        AIAgent agent,
        FunctionInvocationContext context,
        Func<FunctionInvocationContext, CancellationToken, ValueTask<object?>> next,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        deadline.Token.ThrowIfCancellationRequested();

        if (!policy.TryConsume())
        {
            deadline.Cancel();
            throw new InvalidOperationException($"Agent tool invocation budget exceeded ({policy.MaxInvocations} calls).");
        }

        return next(context, cancellationToken);
    }
}
