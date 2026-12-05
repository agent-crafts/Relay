namespace Relay.Agentic.Planning;

/// <summary>A proposed implementation plan. Planning alone does not grant execution authority.</summary>
public sealed record ImplementationPlan(string Objective, IReadOnlyList<PlanStep> Steps);

public sealed record PlanStep(string Id, string Description, string Action);
