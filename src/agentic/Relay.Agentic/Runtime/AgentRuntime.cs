using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Relay.Agentic.Abstractions.Runtime;
using Relay.Agentic.Models;

namespace Relay.Agentic.Runtime;

internal sealed class AgentRuntime(IChatClientFactory chatClientFactory) : IAgentRuntime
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

        var client = _chatClientFactory.Create(request.Agent.Model);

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
