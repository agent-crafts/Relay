using YuMes.Agentic.Abstractions.Mcp;

namespace YuMes.Agentic.Tests;

public sealed class McpConnectionOptionsTests
{
    [Theory]
    [InlineData("http://example.com/mcp")]
    [InlineData("https://example.com:8443/mcp")]
    [InlineData("https://localhost/mcp")]
    [InlineData("https://user@example.com/mcp")]
    [InlineData("https://example.com/mcp#fragment")]
    public void RejectsUnsafeEndpoint(string endpoint) =>
        Assert.Throws<ArgumentException>(() => new McpConnectionOptions(new Uri(endpoint)));

    [Fact]
    public void AnonymousConnectionHasNoCredential()
    {
        var connection = new McpConnectionOptions(new Uri("https://example.com/mcp"));
        Assert.False(connection.RequiresAuthentication);
        Assert.Null(connection.CredentialReference);
    }

    [Fact]
    public void AuthenticatedConnectionPreservesReference()
    {
        var connection = new McpConnectionOptions(new Uri("https://example.com/mcp"), "atlas");
        Assert.True(connection.RequiresAuthentication);
        Assert.Equal("atlas", connection.CredentialReference);
    }

    [Fact]
    public void RejectsBlankCredentialReference() =>
        Assert.Throws<ArgumentException>(() => new McpConnectionOptions(new Uri("https://example.com/mcp"), " "));

    [Fact]
    public void ToolDefinitionPreservesConnectionIdentity()
    {
        var connection = new McpConnectionOptions(new Uri("https://example.com/mcp"), "atlas");
        var tool = new McpToolDefinition("read", "issue_read", "Read issue", connection);

        Assert.Same(connection, tool.Connection);
        Assert.Equal("atlas", tool.Connection.CredentialReference);
    }
}
