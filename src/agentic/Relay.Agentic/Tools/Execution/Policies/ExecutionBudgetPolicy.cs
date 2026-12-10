using Relay.Agentic.Abstractions.Tools;
using Relay.Agentic.Abstractions.Policies;

namespace Relay.Agentic.Tools.Execution.Policies;

internal sealed class ExecutionBudgetPolicy : IToolPolicy<ExecutionBudgetContext, bool>
{
    public Task<bool> EvaluateAsync(ExecutionBudgetContext context, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(context.InvocationCount <= context.MaxInvocations);
    }
}
