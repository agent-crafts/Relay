namespace Relay.Agentic.Abstractions.Policies;

/// <summary>Run-local invocation attempt and mandatory maximum.</summary>
public sealed record ExecutionBudgetContext(int InvocationCount, int MaxInvocations);
