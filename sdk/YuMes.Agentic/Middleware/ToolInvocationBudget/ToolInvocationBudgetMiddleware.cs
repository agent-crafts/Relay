using YuMes.Agentic.Abstractions.Middleware;

namespace YuMes.Agentic.Middleware.ToolInvocationBudget;

/// <summary>Enforces a shared invocation limit across all tools in an agent run.</summary>
internal sealed class ToolInvocationBudgetMiddleware(
    ToolInvocationBudgetOptions? options = null) : IToolMiddleware
{
    private readonly int? _defaultLimit = options?.MaxToolInvocations;
    private int _invocationCount;

    public async ValueTask<object?> InvokeAsync(
        ToolInvocationContext context,
        Func<CancellationToken, ValueTask<object?>> next,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var limit = context.Request.MaxToolInvocations ?? _defaultLimit;
        if (limit is not int maxToolInvocations)
            return await next(cancellationToken);

        // Count attempts atomically because tools may execute concurrently.
        var invocationCount = Interlocked.Increment(ref _invocationCount);
        if (IsBudgetExceeded(invocationCount, maxToolInvocations))
        {
            var reason = $"Agent tool invocation budget exceeded ({maxToolInvocations} calls maximum).";

            // Abort the entire run rather than only rejecting this invocation.
            context.AbortRun(reason);
            throw new InvalidOperationException(reason);
        }

        cancellationToken.ThrowIfCancellationRequested();
        return await next(cancellationToken);
    }

    private static bool IsBudgetExceeded(int invocationCount, int maxToolInvocations) =>
        invocationCount <= 0 || invocationCount > maxToolInvocations;
}
