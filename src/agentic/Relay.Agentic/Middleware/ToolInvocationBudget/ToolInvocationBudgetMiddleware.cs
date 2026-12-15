using Relay.Agentic.Abstractions.Middleware;

namespace Relay.Agentic.Middleware.ToolInvocationBudget;

/// <summary>Limits tool invocation attempts within an agent run.</summary>
internal sealed class ToolInvocationBudgetMiddleware(int maxToolInvocations) : IToolMiddleware
{
    private int _invocationCount;

    public async ValueTask<object?> InvokeAsync(
        ToolInvocationContext context,
        Func<CancellationToken, ValueTask<object?>> next,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var invocationCount = Interlocked.Increment(ref _invocationCount);
        if (invocationCount <= 0 || invocationCount > maxToolInvocations)
        {
            var reason = $"Agent tool invocation budget exceeded ({maxToolInvocations} calls maximum).";
            context.AbortRun(reason);
            throw new InvalidOperationException(reason);
        }

        cancellationToken.ThrowIfCancellationRequested();
        return await next(cancellationToken);
    }
}
