using Relay.Application.Agents.Enums;
using Relay.Agentic.Abstractions.Agents;
using Relay.Agentic.Abstractions.Runtime;
using Relay.Application.Agents.Queries;
using Relay.Domain.Enums;

namespace Relay.Application.Agents.Commands;

public sealed record PlaygroundResult(PlaygroundResultStatus Status, string? Output = null);

public sealed class RunAgentPlaygroundHandler(GetAgentHandler getAgent, IAgentRuntime runtime)
{
    public async Task<PlaygroundResult> HandleAsync(Guid id, string? prompt, CancellationToken token)
    {
        if (string.IsNullOrWhiteSpace(prompt) || prompt.Length > 12000)
            return new(PlaygroundResultStatus.InvalidInput);

        var agent = await getAgent.HandleAsync(id, token);
        if (agent is null)
            return new(PlaygroundResultStatus.NotFound);

        var version = agent.Versions.SingleOrDefault(v => v.Status == AgentVersionStatus.Active);

        if (agent.Status != AgentStatus.Active || version is null
            || !version.HasConfiguredModel || string.IsNullOrWhiteSpace(version.Instructions))
            return new(PlaygroundResultStatus.Unavailable);

        var result = await runtime.RunAsync(new(new AgentDefinition(agent.Name, version.Instructions,
            version.Model, (float)version.Temperature), prompt), token);

        return new(PlaygroundResultStatus.Completed, result.Output);
    }
}
