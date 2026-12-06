using System.Text.Json;
using Microsoft.Extensions.AI;
using Relay.Agentic.Abstractions.Tools;
using Relay.Agentic.Tools;

namespace Relay.Agentic.Tests.Runtime;

public sealed class ToolResolverTests
{
    private static NativeToolDefinition Create(string name = "get_team", string description = "Read team")
        => new(name, description, (Func<string>)(() => "team"));

    [Fact]
    public void Resolve_NoDefinitions_ReturnsEmpty()
    {
        Assert.Empty(ToolResolver.Resolve(null));
        Assert.Empty(ToolResolver.Resolve([]));
    }

    [Fact]
    public async Task Resolve_NativeDefinition_PreservesMetadataAndDefersInvocation()
    {
        var calls = 0;
        Func<string> handler = () => { calls++; return "team"; };

        var function = Assert.IsAssignableFrom<AIFunction>(Assert.Single(
            ToolResolver.Resolve([new NativeToolDefinition("get_team", "Read team", handler)])));

        Assert.Equal("get_team", function.Name);
        Assert.Equal("Read team", function.Description);
        Assert.Equal(0, calls);

        var result = await function.InvokeAsync(new AIFunctionArguments());

        Assert.Equal("team", JsonSerializer.SerializeToElement(result).GetString());
        Assert.Equal(1, calls);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("get team")]
    [InlineData("get.team")]
    public void Resolve_InvalidName_RejectsDefinition(string name)
        => Assert.ThrowsAny<ArgumentException>(() => ToolResolver.Resolve([Create(name)]));

    [Fact]
    public void Resolve_BlankDescription_RejectsDefinition()
        => Assert.ThrowsAny<ArgumentException>(() => ToolResolver.Resolve([Create(description: " ")]));

    [Fact]
    public void Resolve_DuplicateNames_RejectsDefinitions()
        => Assert.Throws<ArgumentException>(() => ToolResolver.Resolve([Create(), Create("GET_TEAM")]));

    [Fact]
    public void Resolve_UnsupportedType_RejectsDefinition()
        => Assert.Throws<NotSupportedException>(() => ToolResolver.Resolve([new UnsupportedTool()]));

    [Fact]
    public void Resolve_NullHandler_RejectsDefinition()
        => Assert.Throws<ArgumentNullException>(() => ToolResolver.Resolve(
            [new NativeToolDefinition("get_team", "Read team", null!)]));

    private sealed record UnsupportedTool() : ToolDefinition("unsupported", "Unsupported tool");
}
