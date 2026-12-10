using Relay.Agentic.Abstractions.Tools;

namespace Relay.Agentic.Tools.Execution.Policies;

/// <summary>Run-local invocation attempt and mandatory maximum.</summary>
public sealed record ExecutionBudgetContext(int InvocationCount, int MaxInvocations);

internal sealed class ExecutionBudgetPolicy : IToolPolicy<ExecutionBudgetContext, bool>
{
    public Task<bool> EvaluateAsync(ExecutionBudgetContext context, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(context);
        return Task.FromResult(IsWithinLimit(context));
    }

    internal static bool IsWithinLimit(ExecutionBudgetContext context) =>
        context.InvocationCount > 0 &&
        context.MaxInvocations > 0 &&
        context.InvocationCount <= context.MaxInvocations;
}
