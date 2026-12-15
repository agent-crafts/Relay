using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Relay.Agentic.Abstractions.Core;
using Relay.Agentic.Providers;

namespace Relay.Agentic.Tests.Runtime;

public sealed class StructuredOutputTests
{
    public sealed record Decision(string Recommendation);

    [Fact]
    public async Task RunAsync_Generic_RequestsSchemaAndReturnsTypedOutput()
    {
        var client = new FakeChatClient("{\"Recommendation\":\"Use CQRS\"}");
        using var provider = CreateProvider(client);
        using var scope = provider.CreateScope();
        var runtime = scope.ServiceProvider.GetRequiredService<IAgentRunner>();

        var response = await runtime.RunAsync<Decision>(Request());

        Assert.Equal("Use CQRS", response.Output.Recommendation);
        Assert.IsType<ChatResponseFormatJson>(client.ResponseFormat);
        Assert.Contains("Earlier question", client.Messages.Select(m => m.Text));
        Assert.Contains("Earlier answer", client.Messages.Select(m => m.Text));
    }

    [Fact]
    public async Task RunAsync_Text_PreservesPlainText()
    {
        var client = new FakeChatClient("Plain text");
        using var provider = CreateProvider(client);
        using var scope = provider.CreateScope();
        var runtime = scope.ServiceProvider.GetRequiredService<IAgentRunner>();

        var response = await runtime.RunAsync(Request());

        Assert.Equal("Plain text", response.Output);
        Assert.IsNotType<ChatResponseFormatJson>(client.ResponseFormat);
    }

    [Fact]
    public async Task RunAsync_Generic_RejectsInvalidJson()
    {
        using var provider = CreateProvider(new FakeChatClient("not JSON"));
        using var scope = provider.CreateScope();
        var runtime = scope.ServiceProvider.GetRequiredService<IAgentRunner>();

        var error = await Record.ExceptionAsync(() => runtime.RunAsync<Decision>(Request()));
        Assert.NotNull(error);
        Assert.Equal("AgentExecution", error.Data["Relay.ExecutionStage"]);
    }

    [Fact]
    public async Task RunAsync_Generic_HonorsCancellation()
    {
        using var provider = CreateProvider(new FakeChatClient("{}"));
        using var scope = provider.CreateScope();
        var runtime = scope.ServiceProvider.GetRequiredService<IAgentRunner>();
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => runtime.RunAsync<Decision>(Request(), cancellation.Token));
    }

    private static AgentRunRequest Request() => new()
    {
        Agent = new AgentDefinition("Architect", "Recommend an architecture."),
        Input = "Make a decision",
        History = [new AgentConversationTurn("Earlier question", "Earlier answer")]
    };

    private static ServiceProvider CreateProvider(FakeChatClient client)
    {
        var services = new ServiceCollection();
        services.AddSingleton<IChatClientFactory>(new FakeFactory(client));
        services.AddAgenticAI(options => options.UseOpenAI(null, "test-model"));
        return services.BuildServiceProvider();
    }

    private sealed class FakeFactory(IChatClient client) : IChatClientFactory
    {
        public IChatClient Create(string? model = null) => client;
    }

    private sealed class FakeChatClient(string output) : IChatClient
    {
        public ChatResponseFormat? ResponseFormat { get; private set; }
        public IReadOnlyList<ChatMessage> Messages { get; private set; } = [];

        public Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages,
            ChatOptions? options = null, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Messages = messages.ToList();
            ResponseFormat = options?.ResponseFormat;
            return Task.FromResult(new ChatResponse(new ChatMessage(ChatRole.Assistant, output)));
        }

        public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(IEnumerable<ChatMessage> messages,
            ChatOptions? options = null, CancellationToken cancellationToken = default)
            => throw new NotSupportedException();

        public object? GetService(Type serviceType, object? serviceKey = null)
            => serviceKey is null && serviceType.IsInstanceOfType(this) ? this : null;

        public void Dispose() { }
    }
}
