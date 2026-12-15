namespace Relay.Agentic.Middleware.ToolInvocationBudget;

/// <summary>Maximum tool invocation attempts per agent run.</summary>
public sealed class ToolInvocationBudgetOptions
{
    /// <summary>Maximum number of tool invocation attempts per run. Defaults to 10 and must be positive.</summary>
    /// <remarks>The next attempt after this limit aborts the run. This is a count, not a time or token limit.</remarks>
    public int MaxToolInvocations { get; set; } = 10;
}
