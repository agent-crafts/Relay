namespace Relay.Agentic.Tools.Execution.Policies.ExecutionBudget;

/// <summary>Run-local invocation attempt and mandatory maximum.</summary>
public sealed record ExecutionBudgetContext(int InvocationCount, int MaxInvocations);
