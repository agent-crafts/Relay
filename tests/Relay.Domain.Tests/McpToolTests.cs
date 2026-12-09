using Relay.Domain.Entities;
using Relay.Domain.Enums;
using Xunit;

namespace Relay.Domain.Tests;

public class McpToolTests
{
    [Fact]
    public void Server_starts_disabled_and_supports_status_changes()
    {
        var server = McpServer.Create("Demo", "https://example.com/mcp");
        Assert.Equal(ToolStatus.Disabled, server.Status);
        server.Enable();
        Assert.Equal(ToolStatus.Active, server.Status);
        server.Disable();
        Assert.Equal(ToolStatus.Disabled, server.Status);
    }

    [Theory]
    [InlineData("http://example.com/mcp")]
    [InlineData("relative")]
    [InlineData("https://user:secret@example.com/mcp")]
    [InlineData("https://example.com/mcp#fragment")]
    public void Invalid_endpoints_are_rejected(string endpoint) =>
        Assert.Throws<ArgumentException>(() => McpServer.Create("Demo", endpoint));

    [Fact]
    public void Remote_metadata_is_linked_to_common_tool_and_server()
    {
        var tool = Tool.Create("demo_read", "Read", "Reads data", ToolType.Mcp);
        var server = McpServer.Create("Demo", "https://example.com/mcp");
        var metadata = McpTool.Create(tool, server, "read", """{"type":"object"}""");
        Assert.Equal(tool.Id, metadata.ToolId);
        Assert.Equal(server.Id, metadata.McpServerId);
        Assert.Equal("read", metadata.RemoteName);
        Assert.Equal(ToolStatus.Disabled, tool.Status);
        Assert.Empty(tool.UserPermissions);
    }

    [Fact]
    public void Native_tools_cannot_have_mcp_metadata()
    {
        var tool = Tool.Create("read", "Read", "Reads data", ToolType.Native);
        var server = McpServer.Create("Demo", "https://example.com/mcp");
        Assert.Throws<ArgumentException>(() => McpTool.Create(tool, server, "read", """{"type":"object"}"""));
    }

    [Theory]
    [InlineData("[]")]
    [InlineData("{}")]
    [InlineData("{\"type\":\"string\"}")]
    public void Non_object_schemas_are_rejected(string schema)
    {
        var tool = Tool.Create("read", "Read", "Reads data", ToolType.Mcp);
        var server = McpServer.Create("Demo", "https://example.com/mcp");
        Assert.Throws<ArgumentException>(() => McpTool.Create(tool, server, "read", schema));
    }
}
