namespace YuMes.Agentic.Middleware.ToolInvocationBudget;

/// <summary>Configures the maximum number of tool invocation attempts allowed per agent run.</summary>
public sealed class ToolInvocationBudgetOptions
{
    /// <summary>Gets or sets the invocation limit. Defaults to 10 and must be positive.</summary>
    /// <remarks>The first attempt beyond this limit aborts the run. This limit counts attempts, not tokens or elapsed time.</remarks>
    public int MaxToolInvocations { get; set; } = 10;
}
