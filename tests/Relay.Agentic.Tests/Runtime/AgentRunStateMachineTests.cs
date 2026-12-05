using Relay.Agentic.Runtime;

namespace Relay.Agentic.Tests.Runtime;

public sealed class AgentRunStateMachineTests
{
    [Fact]
    public void ValidLifecycle_ReachesAwaitingApproval()
    {
        var run = new AgentRunStateMachine();
        run.TransitionTo(AgentRunState.Planning);
        run.TransitionTo(AgentRunState.ValidatingPlan);
        run.TransitionTo(AgentRunState.AwaitingApproval);

        Assert.Equal(AgentRunState.AwaitingApproval, run.State);
    }

    [Fact]
    public void CannotSkipPlanValidation()
    {
        var run = new AgentRunStateMachine();
        Assert.Throws<InvalidOperationException>(() => run.TransitionTo(AgentRunState.Executing));
        Assert.Equal(AgentRunState.Created, run.State);
    }

    [Fact]
    public void CompletedRun_IsTerminal()
    {
        var run = new AgentRunStateMachine();
        run.TransitionTo(AgentRunState.Planning);
        run.TransitionTo(AgentRunState.ValidatingPlan);
        run.TransitionTo(AgentRunState.AwaitingApproval);
        run.TransitionTo(AgentRunState.Executing);
        run.TransitionTo(AgentRunState.Evaluating);
        run.TransitionTo(AgentRunState.Completed);

        Assert.False(run.CanTransitionTo(AgentRunState.Planning));
    }
}
