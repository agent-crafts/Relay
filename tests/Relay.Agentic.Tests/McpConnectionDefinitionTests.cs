using Relay.Agentic.Abstractions.Tools.Mcp;

namespace Relay.Agentic.Tests;

public sealed class McpConnectionDefinitionTests
{
    [Theory]
    [InlineData("http://example.com/mcp")]
    [InlineData("https://example.com:8443/mcp")]
    [InlineData("https://localhost/mcp")]
    [InlineData("https://user@example.com/mcp")]
    [InlineData("https://example.com/mcp#fragment")]
    public void RejectsUnsafeEndpoint(string endpoint) =>
        Assert.Throws<ArgumentException>(() => new McpConnectionDefinition(new Uri(endpoint)));

    [Fact]
    public void AnonymousConnectionHasNoCredential()
    {
        var connection = new McpConnectionDefinition(new Uri("https://example.com/mcp"));
        Assert.False(connection.RequiresAuthentication);
        Assert.Null(connection.CredentialReference);
    }

    [Fact]
    public void AuthenticatedConnectionPreservesReference()
    {
        var connection = new McpConnectionDefinition(new Uri("https://example.com/mcp"), "atlas");
        Assert.True(connection.RequiresAuthentication);
        Assert.Equal("atlas", connection.CredentialReference);
    }

    [Fact]
    public void RejectsBlankCredentialReference() =>
        Assert.Throws<ArgumentException>(() => new McpConnectionDefinition(new Uri("https://example.com/mcp"), " "));

    [Fact]
    public void ToolDefinitionPreservesConnectionIdentity()
    {
        var tool = new McpToolDefinition("read", "Read issue", new Uri("https://example.com/mcp"), "issue_read")
        {
            CredentialReference = "atlas"
        };
        Assert.Equal("atlas", tool.GetConnection().CredentialReference);
        Assert.Equal(tool.Endpoint, tool.GetConnection().Endpoint);
    }
}
