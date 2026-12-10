using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Relay.Agentic.Tools.Execution.Middleware;

internal sealed class ExecutionBudgetMiddleware(
    int maxInvocations,
    CancellationTokenSource deadline) : IToolMiddleware
{
    private readonly int _maxInvocations = maxInvocations > 0 ? maxInvocations : throw new ArgumentOutOfRangeException(nameof(maxInvocations));
    private readonly CancellationTokenSource _deadline = deadline ?? throw new ArgumentNullException(nameof(deadline));
    private int _invocationCount;
    private int _exceeded;

    public bool IsExceeded => Volatile.Read(ref _exceeded) != 0;

    public async ValueTask<object?> InvokeAsync(
        AIAgent agent,
        FunctionInvocationContext context,
        Func<FunctionInvocationContext, CancellationToken, ValueTask<object?>> next,
        CancellationToken cancellationToken)
    {
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, _deadline.Token);
        var token = linked.Token;
        token.ThrowIfCancellationRequested();

        var attempt = Interlocked.Increment(ref _invocationCount);
        if (attempt <= 0 || attempt > _maxInvocations)
            RejectExecution();

        token.ThrowIfCancellationRequested();
        return await next(context, token);
    }

    private void RejectExecution()
    {
        Interlocked.Exchange(ref _exceeded, 1);
        _deadline.Cancel();
        throw new InvalidOperationException($"Agent tool invocation budget exceeded ({_maxInvocations} calls maximum).");
    }
}
