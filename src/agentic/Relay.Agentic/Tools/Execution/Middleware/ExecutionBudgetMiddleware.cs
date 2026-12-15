using Relay.Agentic.Abstractions.Middleware;
using Relay.Agentic.Abstractions.Tools;

namespace Relay.Agentic.Tools.Execution.Middleware;

internal sealed class ExecutionBudgetMiddleware(int maxToolInvocations) : IToolMiddleware
{
    private int _invocationCount;

    public async ValueTask<object?> InvokeAsync(
        ToolInvocationContext context,
        Func<CancellationToken, ValueTask<object?>> next,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var attempt = Interlocked.Increment(ref _invocationCount);
        if (attempt <= 0 || attempt > maxToolInvocations)
        {
            var reason = $"Agent tool invocation budget exceeded ({maxToolInvocations} calls maximum).";
            context.AbortRun(reason);
            throw new InvalidOperationException(reason);
        }

        cancellationToken.ThrowIfCancellationRequested();
        return await next(cancellationToken);
    }
}
