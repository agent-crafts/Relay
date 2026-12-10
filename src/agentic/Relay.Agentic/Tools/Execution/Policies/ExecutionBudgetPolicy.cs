using Relay.Agentic.Abstractions.Policies;
 
namespace Relay.Agentic.Tools.Execution.Policies;

internal sealed class ExecutionBudgetPolicy : IPolicy<ExecutionBudgetContext, bool>
{
    public ValueTask<bool> EvaluateAsync(ExecutionBudgetContext context, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return ValueTask.FromResult(context.InvocationCount <= context.MaxInvocations);
    }
}
