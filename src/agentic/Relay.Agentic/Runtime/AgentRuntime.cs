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

        var stage = "ToolResolution";
        try
        {
            await using var scope = new McpClientScope(mcpClientFactory);
            var tools = await ToolResolver.ResolveAsync(request.Tools, scope, cancellationToken);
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
            var response = await agent.RunAsync(messages, cancellationToken: cancellationToken);
            stage = "ToolCleanup";
            return new AgentRunResult(response.Text);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            exception.Data["Relay.ExecutionStage"] = stage;
            throw;
        }
    }
}
