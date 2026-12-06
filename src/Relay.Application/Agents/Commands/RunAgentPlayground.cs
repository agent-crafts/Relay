using Relay.Application.Agents.Enums;
using Relay.Agentic.Abstractions.Agents;
using Relay.Agentic.Abstractions.Runtime;
using Relay.Application.Agents.Queries;
using Relay.Domain.Enums;

namespace Relay.Application.Agents.Commands;

public sealed record PlaygroundResult(PlaygroundResultStatus Status, string? Output = null, Guid? ActiveVersionId = null);

public sealed class RunAgentPlaygroundHandler(GetAgentHandler getAgent, IAgentRuntime runtime)
{
    public async Task<PlaygroundResult> HandleAsync(Guid id, string? prompt, IReadOnlyList<AgentConversationTurn> history, Guid? conversationVersion, CancellationToken token)
    {
        if (string.IsNullOrWhiteSpace(prompt) || prompt.Length > 12000)
            return new(PlaygroundResultStatus.InvalidInput);

        if (history.Count > 20 || history.Any(t => t is null || string.IsNullOrWhiteSpace(t.User)
            || t.User.Length > 12000 || string.IsNullOrWhiteSpace(t.Assistant) || t.Assistant.Length > 64000)
            || history.Sum(t => (long)t.User.Length + t.Assistant.Length) > 128000)
            return new(PlaygroundResultStatus.InvalidInput);

        var agent = await getAgent.HandleAsync(id, token);
        if (agent is null)
            return new(PlaygroundResultStatus.NotFound);

        var version = agent.Versions.SingleOrDefault(v => v.Status == AgentVersionStatus.Active);

        if (agent.Status != AgentStatus.Active || version is null
            || !version.HasConfiguredModel || string.IsNullOrWhiteSpace(version.Instructions))
            return new(PlaygroundResultStatus.Unavailable);

        if (history.Count > 0 && conversationVersion != version.Id)
            return new(PlaygroundResultStatus.VersionChanged);

        var instructions = version.Instructions + "\n\nPlayground presentation formats: use fenced mermaid for diagrams, math for LaTeX, chart for JSON with type (bar or line), labels and values arrays, and ui for JSON with title and fields (each with label and type: text, email, password or checkbox). Use these only when useful. UI previews are local and do not execute actions.";

        var result = await runtime.RunAsync(new(new AgentDefinition(agent.Name, instructions,
            version.Model, (float)version.Temperature), prompt, history), token);

        return new(PlaygroundResultStatus.Completed, result.Output, version.Id);
    }
}
