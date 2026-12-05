using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Relay.Agentic.Abstractions.Runtime;

namespace Relay.Agentic.Runtime;

internal sealed class AgentRuntime(IChatClient chatClient) : IAgentRuntime
{
    private readonly IChatClient _chatClient = chatClient ?? throw new ArgumentNullException(nameof(chatClient));

    public async Task<AgentRunResult> RunAsync(AgentRunRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(request.Agent);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Agent.Name);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Agent.Instructions);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Input);
        cancellationToken.ThrowIfCancellationRequested();

        var agent = _chatClient.AsAIAgent(name: request.Agent.Name, instructions: request.Agent.Instructions);
        var response = await agent.RunAsync(request.Input, cancellationToken: cancellationToken);
        return new AgentRunResult(response.Text);
    }
}
