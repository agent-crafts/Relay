using Relay.Agentic.Abstractions.Tools;

namespace Relay.Application.Tools.Execution.Middleware;

/// <summary>Relay's per-run tool invocation budget.</summary>
public sealed class ExecutionBudgetMiddleware : IToolMiddleware
{
    private const int MaxToolInvocations = 10;
    private int _invocationCount;

    public async ValueTask<object?> InvokeAsync(
        ToolInvocationContext context,
        Func<CancellationToken, ValueTask<object?>> next,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (Interlocked.Increment(ref _invocationCount) > MaxToolInvocations)
        {
            const string reason = "Agent tool invocation budget exceeded (10 calls maximum).";
            context.AbortRun(reason);
            throw new InvalidOperationException(reason);
        }

        cancellationToken.ThrowIfCancellationRequested();
        return await next(cancellationToken);
    }
}
