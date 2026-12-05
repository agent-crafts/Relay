namespace Relay.Agentic.Runtime;

/// <summary>Execution lifecycle is separate from an agent's configuration lifecycle.</summary>
public enum AgentRunState
{
    Created,
    Planning,
    ValidatingPlan,
    AwaitingApproval,
    Executing,
    Evaluating,
    Completed,
    Failed,
    Cancelled
}
