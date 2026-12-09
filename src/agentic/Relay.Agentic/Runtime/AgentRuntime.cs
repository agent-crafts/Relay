using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Relay.Agentic.Abstractions.Runtime;
using Relay.Agentic.Models;
using Relay.Agentic.Tools;
using Relay.Agentic.Tools.Mcp;

namespace Relay.Agentic.Runtime;

internal sealed class AgentRuntime(IChatClientFactory chatClientFactory, McpClientFactory mcpClientFactory) : IAgentRuntime
{
    private readonly IChatClientFactory _chatClientFactory = chatClientFactory ?? throw new ArgumentNullException(nameof(chatClientFactory));

    public async Task<AgentRunResult> RunAsync(AgentRunRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(request.Agent);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Agent.Name);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Agent.Instructions);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Input);
        cancellationToken.ThrowIfCancellationRequested();

        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        deadline.CancelAfter(TimeSpan.FromMinutes(2));
        var invocationCount = 0;
        void BeforeInvocation()
        {
            deadline.Token.ThrowIfCancellationRequested();
            if (Interlocked.Increment(ref invocationCount) <= 10) return;
            deadline.Cancel();
            throw new InvalidOperationException("Agent tool invocation budget exceeded (10 calls).");
        }

        var stage = "ToolResolution";
        try
        {
            await using var scope = new McpClientScope(mcpClientFactory);
            var tools = await ToolResolver.ResolveAsync(request.Tools, scope, deadline.Token, BeforeInvocation);
            stage = "ModelSetup";

            var client = _chatClientFactory.Create(request.Agent.Model);

            var agent = client.AsAIAgent(new ChatClientAgentOptions
            {
                Name = request.Agent.Name,
                ChatOptions = new ChatOptions
                {
                    Instructions = request.Agent.Instructions,
                    Temperature = request.Agent.Temperature,
                    Tools = tools.Count == 0 ? null : tools.ToList()
                }
            });

            var messages = new List<ChatMessage>();

            foreach (var turn in request.History ?? [])
            {
                messages.Add(new ChatMessage(ChatRole.User, turn.User));
                messages.Add(new ChatMessage(ChatRole.Assistant, turn.Assistant));
            }

            messages.Add(new ChatMessage(ChatRole.User, request.Input));

            stage = "AgentExecution";
            var response = await agent.RunAsync(messages, cancellationToken: deadline.Token);
            deadline.Token.ThrowIfCancellationRequested();
            stage = "ToolCleanup";
            return new AgentRunResult(response.Text);
        }
        catch (Exception exception) when (deadline.IsCancellationRequested && !cancellationToken.IsCancellationRequested)
        {
            var failure = new TimeoutException(invocationCount > 10
                ? "Agent tool invocation budget exceeded (10 calls)."
                : "Agent execution exceeded the two-minute deadline.", exception);
            failure.Data["Relay.ExecutionStage"] = stage;
            throw failure;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            exception.Data["Relay.ExecutionStage"] = stage;
            throw;
        }
    }
}
