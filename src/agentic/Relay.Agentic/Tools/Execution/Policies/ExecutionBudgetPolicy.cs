using Relay.Agentic.Abstractions.Tools;

namespace Relay.Agentic.Tools.Execution.Policies;

/// <summary>Run-local invocation attempt and mandatory maximum.</summary>
public sealed record ExecutionBudgetContext(int InvocationCount, int MaxInvocations);

internal sealed class ExecutionBudgetPolicy : IToolPolicy<ExecutionBudgetContext, bool>
{
    public Task<bool> EvaluateAsync(ExecutionBudgetContext context, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(context.InvocationCount <= context.MaxInvocations);
    }
}
