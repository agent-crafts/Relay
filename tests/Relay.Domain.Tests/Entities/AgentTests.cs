using Relay.Domain.Entities;
using Relay.Domain.Enums;

namespace Relay.Domain.Tests.Entities;

public class AgentTests
{
    [Fact]
    public void Update_validates_all_fields_before_mutating_the_agent()
    {
        var agent = Agent.Create("  Mira  ", AgentRole.Planner, "Draft a plan.");
        Assert.Equal("Mira", agent.Name);

        Assert.Throws<ArgumentOutOfRangeException>(() => agent.Update("Other name", (AgentRole)100, null, AgentStatus.Active));
        Assert.Equal("Mira", agent.Name);
        Assert.Null(agent.UpdatedAtUtc);

        agent.Update("Mira Chen", AgentRole.Planner, "  Draft and review a plan.  ", AgentStatus.Disabled);
        Assert.Equal("Mira Chen", agent.Name);
        Assert.Equal("Draft and review a plan.", agent.Description);
        Assert.Equal(AgentStatus.Disabled, agent.Status);
        Assert.NotNull(agent.UpdatedAtUtc);
    }

    [Fact]
    public void Soft_delete_retains_the_record_and_prevents_edits()
    {
        var agent = Agent.Create("Mira", AgentRole.Planner, null);
        var draft = agent.AddDraft("Draft a plan.", "test-model", 0.20m);
        agent.SoftDelete();
        var deletedAt = agent.DeletedAtUtc;
        Assert.NotNull(deletedAt);
        Assert.Equal(deletedAt, agent.UpdatedAtUtc);

        agent.SoftDelete();
        Assert.Equal(deletedAt, agent.DeletedAtUtc);
        Assert.Equal("Mira", agent.Name);
        Assert.Throws<InvalidOperationException>(() => agent.Update("Other", AgentRole.Planner, null, AgentStatus.Active));
        Assert.False(agent.CanActivate(draft));
        Assert.Same(draft, Assert.Single(agent.Versions));
    }

    [Fact]
    public void Publishing_archives_the_previous_version_and_freezes_its_settings()
    {
        var agent = Agent.Create("Mira", AgentRole.Planner, null);
        var first = agent.AddDraft("Draft a plan.", "test-model", 0.20m);
        Assert.Throws<ArgumentOutOfRangeException>(() => agent.AddDraft("Other", "test-model", 0.123m));
        agent.Activate(first);
        var second = agent.AddDraft("Review the plan.", "test-model", 0.20m);
        Assert.Equal(2, second.VersionNumber);
        agent.Update("Mira", AgentRole.Planner, null, AgentStatus.Disabled);
        Assert.Throws<InvalidOperationException>(() => agent.Activate(second));
        agent.Update("Mira", AgentRole.Planner, null, AgentStatus.Active);
        agent.Activate(second);
        Assert.Equal(AgentVersionStatus.Archived, first.Status);
        Assert.NotNull(first.ActivatedAtUtc);
        Assert.Equal(AgentVersionStatus.Active, second.Status);
        Assert.Throws<InvalidOperationException>(() => agent.UpdateDraft(first, "Other", "test-model", 0.20m));
    }
}