using YuMes.Domain.Catalogs;
using YuMes.Domain.Entities;
using YuMes.Domain.Enums;
using Xunit;

namespace YuMes.Domain.Tests;

public class McpToolTests
{
    [Fact]
    public void Server_starts_disabled_and_supports_enable_disable()
    {
        var server = McpServer.Create("Demo", "https://example.com/mcp");
        Assert.False(server.IsEnabled);
        server.Enable();
        Assert.True(server.IsEnabled);
        server.Disable();
        Assert.False(server.IsEnabled);
    }

    [Theory]
    [InlineData(McpAuthenticationType.None)]
    [InlineData(McpAuthenticationType.BearerToken)]
    [InlineData(McpAuthenticationType.Basic)]
    [InlineData(McpAuthenticationType.ApiKey)]
    public void Server_can_be_registered_without_a_credential(McpAuthenticationType type)
    {
        var server = McpServer.Create("Demo", "https://example.com/mcp", type, "server-cog");
        Assert.Equal(type, server.AuthenticationType);
        Assert.Equal("server-cog", server.Icon);
        Assert.Null(server.ProtectedCredential);
        Assert.Null(server.ExpiresAtUtc);
        Assert.False(server.IsEnabled);
    }

    [Fact]
    public void Server_rejects_unknown_authentication_types_and_icons()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => McpServer.Create("Demo", "https://example.com/mcp", (McpAuthenticationType)99));
        Assert.Throws<ArgumentException>(() => McpServer.Create("Demo", "https://example.com/mcp", icon: "https://example.com/icon"));
        Assert.Equal(McpServerIcons.Default, McpServer.Create("Demo", "https://example.com/mcp").Icon);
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
        var tool = Tool.Create("demo_read", "Read", "Reads data", ToolType.Mcp, """{"type":"object"}""");
        var server = McpServer.Create("Demo", "https://example.com/mcp");
        var metadata = McpTool.Create(tool, server, "read");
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
        Assert.Throws<ArgumentException>(() => McpTool.Create(tool, server, "read"));
    }

}
