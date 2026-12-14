using Relay.Application.Tools.Mcp;

namespace Relay.Application.Tests;

public sealed class GitHubReadPolicyTests
{
    [Theory]
    [InlineData("issue_read", "agent-crafts", "Relay", "get", true)]
    [InlineData("issue_read", "agent-crafts", "Other", "get", false)]
    [InlineData("issue_read", "other", "Relay", "get", false)]
    [InlineData("issue_read", "agent-crafts", "Relay", "delete", false)]
    [InlineData("create_pull_request", "agent-crafts", "Relay", "get", false)]
    public void EnforcesRepositoryAndOperation(string tool, string owner, string repo, string method, bool expected)
    {
        var args = new Dictionary<string, object?> { ["owner"] = owner, ["repo"] = repo, ["method"] = method, ["issue_number"] = 11 };
        Assert.Equal(expected, GitHubReadPolicy.Allows(tool, "agent-crafts/Relay", args));
    }

    [Fact]
    public void MissingGrantDenies() =>
        Assert.False(GitHubReadPolicy.Allows("issue_read", null, new Dictionary<string, object?>()));

    [Fact]
    public void ExtraArgumentsDeny()
    {
        var args = new Dictionary<string, object?> { ["owner"] = "agent-crafts", ["repo"] = "Relay", ["method"] = "get", ["other"] = "value" };
        Assert.False(GitHubReadPolicy.Allows("issue_read", "agent-crafts/Relay", args));
    }
}
