namespace Relay.Agentic.Tools.Execution.Middleware;

/// <summary>Maximum tool invocation attempts per agent run.</summary>
public sealed class ExecutionBudgetOptions
{
    public int MaxToolInvocations { get; set; } = 10;
}
