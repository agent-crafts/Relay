namespace Relay.Agentic.Runtime;

/// <summary>Explicitly constrains lifecycle transitions; does not execute any agent or tool.</summary>
public sealed class AgentRunStateMachine
{
    private static readonly IReadOnlyDictionary<AgentRunState, AgentRunState[]> Allowed =
        new Dictionary<AgentRunState, AgentRunState[]>
        {
            [AgentRunState.Created] = [AgentRunState.Planning, AgentRunState.Cancelled],
            [AgentRunState.Planning] = [AgentRunState.ValidatingPlan, AgentRunState.Failed, AgentRunState.Cancelled],
            [AgentRunState.ValidatingPlan] = [AgentRunState.AwaitingApproval, AgentRunState.Failed, AgentRunState.Cancelled],
            [AgentRunState.AwaitingApproval] = [AgentRunState.Executing, AgentRunState.Cancelled],
            [AgentRunState.Executing] = [AgentRunState.Evaluating, AgentRunState.Failed, AgentRunState.Cancelled],
            [AgentRunState.Evaluating] = [AgentRunState.Completed, AgentRunState.Failed, AgentRunState.Cancelled],
            [AgentRunState.Completed] = [],
            [AgentRunState.Failed] = [],
            [AgentRunState.Cancelled] = []
        };

    public AgentRunState State { get; private set; } = AgentRunState.Created;

    public bool CanTransitionTo(AgentRunState next) => Allowed[State].Contains(next);

    public void TransitionTo(AgentRunState next)
    {
        if (!CanTransitionTo(next))
            throw new InvalidOperationException($"Invalid agent run transition: {State} -> {next}.");

        State = next;
    }
}
