using Relay.Agentic.Abstractions.Middleware;

namespace Relay.Agentic.Middleware.ToolInvocationBudget;

/// <summary>Enforces a shared invocation limit across all tools in an agent run.</summary>
internal sealed class ToolInvocationBudgetMiddleware(
    int maxToolInvocations) : IToolMiddleware
{
    private int _invocationCount;

    public async ValueTask<object?> InvokeAsync(
        ToolInvocationContext context,
        Func<CancellationToken, ValueTask<object?>> next,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        // Count attempts atomically because tools may execute concurrently.
        var invocationCount = Interlocked.Increment(ref _invocationCount);
        if (IsBudgetExceeded(invocationCount))
        {
            var reason = $"Agent tool invocation budget exceeded ({maxToolInvocations} calls maximum).";

            // Abort the entire run rather than only rejecting this invocation.
            context.AbortRun(reason);
            throw new InvalidOperationException(reason);
        }

        cancellationToken.ThrowIfCancellationRequested();
        return await next(cancellationToken);
    }

    private bool IsBudgetExceeded(int invocationCount) =>
        invocationCount <= 0 || invocationCount > maxToolInvocations;
}
