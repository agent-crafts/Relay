using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Relay.Agentic.Tools.Execution.Middleware;

internal sealed class ExecutionBudgetMiddleware(Action checkBudget)
{
    public ValueTask<object?> InvokeAsync(
        AIAgent agent,
        FunctionInvocationContext context,
        Func<FunctionInvocationContext, CancellationToken, ValueTask<object?>> next,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        checkBudget();
        return next(context, cancellationToken);
    }
}
