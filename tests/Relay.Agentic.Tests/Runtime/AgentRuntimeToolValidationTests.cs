using Microsoft.Extensions.DependencyInjection;
using Relay.Agentic.Abstractions.Agents;
using Relay.Agentic.Abstractions.Runtime;
using Relay.Agentic.Abstractions.Tools;
using Relay.Agentic.Abstractions.Tools.Native;

namespace Relay.Agentic.Tests.Runtime;

public sealed class AgentRuntimeToolValidationTests
{
    private static NativeToolDefinition Create(string name = "get_team", string description = "Read team")
        => new(name, description, (Func<string>)(() => "team"));

    private static async Task RunAsync(params ToolDefinition[] tools)
    {
        var services = new ServiceCollection();
        services.AddAgenticAI(options => options.UseOpenAI(null, "test-model"));

        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        var runtime = scope.ServiceProvider.GetRequiredService<IAgentRuntime>();
        var request = new AgentRunRequest(new AgentDefinition("Atlas", "Plan work"), "Plan a task",
            Tools: tools);

        await runtime.RunAsync(request);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("get team")]
    [InlineData("get.team")]
    public async Task RunAsync_InvalidToolName_RejectsBeforeProviderCreation(string name)
        => await Assert.ThrowsAnyAsync<ArgumentException>(() => RunAsync(Create(name)));

    [Fact]
    public async Task RunAsync_BlankDescription_RejectsBeforeProviderCreation()
        => await Assert.ThrowsAnyAsync<ArgumentException>(() => RunAsync(Create(description: " ")));

    [Fact]
    public async Task RunAsync_DuplicateNames_RejectsBeforeProviderCreation()
        => await Assert.ThrowsAsync<ArgumentException>(() => RunAsync(Create(), Create("GET_TEAM")));

    [Fact]
    public async Task RunAsync_UnsupportedType_RejectsBeforeProviderCreation()
        => await Assert.ThrowsAsync<NotSupportedException>(() => RunAsync(new UnsupportedTool()));

    [Fact]
    public async Task RunAsync_NullHandler_RejectsBeforeProviderCreation()
        => await Assert.ThrowsAsync<ArgumentNullException>(() => RunAsync(
            new NativeToolDefinition("get_team", "Read team", null!)));

    [Fact]
    public async Task RunAsync_ValidTool_DoesNotInvokeDuringResolution()
    {
        var calls = 0;
        Func<string> handler = () => { calls++; return "team"; };

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => RunAsync(
            new NativeToolDefinition("get_team", "Read team", handler)));

        Assert.Equal("OpenAI API key is not configured.", error.Message);
        Assert.Equal(0, calls);
    }

    private sealed record UnsupportedTool() : ToolDefinition("unsupported", "Unsupported tool");
}
