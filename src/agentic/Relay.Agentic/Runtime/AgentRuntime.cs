using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Relay.Agentic.Abstractions.Runtime;

namespace Relay.Agentic.Runtime;

internal sealed class AgentRuntime(IChatClient? chatClient, Func<string, IChatClient>? modelClient = null) : IAgentRuntime
{
    private readonly IChatClient? _chatClient = chatClient;

    public async Task<AgentRunResult> RunAsync(AgentRunRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(request.Agent);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Agent.Name);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Agent.Instructions);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Input);
        cancellationToken.ThrowIfCancellationRequested();

        var client = request.Agent.Model is { Length: > 0 } model
            ? (modelClient ?? throw new InvalidOperationException("No model selector configured."))(model)
            : _chatClient ?? throw new InvalidOperationException("No default model client configured.");

        var agent = client.AsAIAgent(new ChatClientAgentOptions
        {
            Name = request.Agent.Name,
            ChatOptions = new ChatOptions
            {
                Instructions = request.Agent.Instructions,
                Temperature = request.Agent.Temperature
            }
        });

        var response = await agent.RunAsync(request.Input, cancellationToken: cancellationToken);

        return new AgentRunResult(response.Text);
    }
}
