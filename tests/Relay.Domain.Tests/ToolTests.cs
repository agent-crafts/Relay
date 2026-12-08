using Relay.Domain.Entities;
using Relay.Domain.Enums;
using Xunit;

namespace Relay.Domain.Tests;

public class ToolTests
{
    [Fact]
    public void New_tool_is_disabled_and_can_change_status()
    {
        var tool = Tool.Create("list_agents", "List agents", "Lists agents", ToolType.Native);
        Assert.Equal(ToolStatus.Disabled, tool.Status);
        tool.Enable();
        Assert.Equal(ToolStatus.Active, tool.Status);
        tool.Disable();
        Assert.Equal(ToolStatus.Disabled, tool.Status);
    }

    [Fact]
    public void Soft_delete_is_idempotent_and_prevents_status_changes()
    {
        var tool = Tool.Create("list_agents", "List agents", "Lists agents", ToolType.Native);
        tool.Enable();
        tool.SoftDelete();
        var deleted = tool.DeletedAtUtc;
        Assert.NotNull(deleted);
        tool.SoftDelete();
        Assert.Equal(deleted, tool.DeletedAtUtc);
        Assert.Throws<InvalidOperationException>(tool.Enable);
        Assert.Throws<InvalidOperationException>(tool.Disable);
    }

    [Theory]
    [InlineData("")]
    [InlineData("invalid name")]
    [InlineData("invalid.name")]
    public void Invalid_names_are_rejected(string name) =>
        Assert.ThrowsAny<ArgumentException>(() => Tool.Create(name, "Name", "Description", ToolType.Native));
    [Fact]
    public void Permissions_are_unique_revocable_and_blocked_after_deletion()
    {
        var tool = Tool.Create("test", "Test", "Description", ToolType.Native);
        Assert.False(tool.IsAllowed(AgentRole.Architect));
        tool.GrantPermission(AgentRole.Architect);
        tool.GrantPermission(AgentRole.Architect);
        Assert.Single(tool.Permissions);
        tool.RevokePermission(AgentRole.Architect);
        Assert.Empty(tool.Permissions);
        tool.SoftDelete();
        Assert.Throws<InvalidOperationException>(() => tool.GrantPermission(AgentRole.Architect));
    }
}
