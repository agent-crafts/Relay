using Relay.Agentic.Abstractions.Agents;
using Relay.Agentic.Abstractions.Runtime;
using Relay.Application.Agents.Queries;
using Relay.Domain.Enums;

namespace Relay.Application.Agents.Commands;

public enum PlaygroundStatus { Completed, NotFound, Unavailable, InvalidInput }
public sealed record PlaygroundResult(PlaygroundStatus Status, string? Output = null);

public sealed class RunAgentPlaygroundHandler(GetAgentHandler getAgent, IAgentRuntime runtime)
{
    public async Task<PlaygroundResult> HandleAsync(Guid id, Guid versionId, string? prompt, CancellationToken token)
    {
        if (string.IsNullOrWhiteSpace(prompt) || prompt.Length > 12000)
            return new(PlaygroundStatus.InvalidInput);
        var agent = await getAgent.HandleAsync(id, token);
        var version = agent?.Versions.SingleOrDefault(v => v.Id == versionId);
        if (agent is null || version is null) return new(PlaygroundStatus.NotFound);
        if (agent.Status != AgentStatus.Active || version.Status is not (AgentVersionStatus.Active or AgentVersionStatus.Draft)
            || !version.HasConfiguredModel || string.IsNullOrWhiteSpace(version.Instructions))
            return new(PlaygroundStatus.Unavailable);
        var result = await runtime.RunAsync(new(new AgentDefinition(agent.Name, version.Instructions,
            version.Model, (float)version.Temperature), prompt), token);
        return new(PlaygroundStatus.Completed, result.Output);
    }
}
