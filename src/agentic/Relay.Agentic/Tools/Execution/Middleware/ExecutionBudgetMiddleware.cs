using Relay.Agentic.Abstractions.Tools;
using Relay.Agentic.Tools.Execution.Policies;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace Relay.Agentic.Tools.Execution.Middleware;

internal sealed class ExecutionBudgetMiddleware(
    IToolPolicy<ExecutionBudgetContext, bool> policy,
    int maxInvocations,
    CancellationTokenSource deadline)
{
    private readonly IToolPolicy<ExecutionBudgetContext, bool> _policy = policy ?? throw new ArgumentNullException(nameof(policy));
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

        var budgetContext = new ExecutionBudgetContext(
            Interlocked.Increment(ref _invocationCount), _maxInvocations);

        if (!ExecutionBudgetPolicy.IsWithinLimit(budgetContext) ||
            !await _policy.EvaluateAsync(budgetContext, token))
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
