using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Relay.Agentic.Agents;

namespace Relay.Agentic.Runtime;

/// <summary>Creates and runs single-turn agents using a caller-configured model client.</summary>
public sealed class AgentRuntime(IChatClient chatClient)
{
    private readonly IChatClient _chatClient = chatClient ?? throw new ArgumentNullException(nameof(chatClient));

    public AIAgent Create(AgentDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentException.ThrowIfNullOrWhiteSpace(definition.Name);
        ArgumentException.ThrowIfNullOrWhiteSpace(definition.Instructions);

        return _chatClient.AsAIAgent(
            name: definition.Name,
            instructions: definition.Instructions);
    }

    public Task<AgentResponse> RunAsync(
        AgentDefinition definition,
        string input,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(input);
        cancellationToken.ThrowIfCancellationRequested();

        return Create(definition).RunAsync(input, cancellationToken: cancellationToken);
    }
}
