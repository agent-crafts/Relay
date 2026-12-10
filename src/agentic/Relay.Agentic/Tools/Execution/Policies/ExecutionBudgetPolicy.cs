namespace Relay.Agentic.Tools.Execution.Policies;

internal sealed class ExecutionBudgetPolicy(int maxInvocations)
{
    private int _invocationCount;

    public int MaxInvocations { get; } = maxInvocations > 0
        ? maxInvocations
        : throw new ArgumentOutOfRangeException(nameof(maxInvocations));

    public bool IsExceeded => Volatile.Read(ref _invocationCount) > MaxInvocations;

    public bool TryConsume() => Interlocked.Increment(ref _invocationCount) <= MaxInvocations;
}
