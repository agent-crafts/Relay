using Relay.Application.Agents.Enums;
using Relay.Application.Agents.Playground;
using Relay.Agentic.Abstractions.Agents;
using Relay.Agentic.Abstractions.Runtime;
using Relay.Agentic.Abstractions.Tools;
using Relay.Agentic.Abstractions.Tools.Native;
using Relay.Application.Agents.Queries;
using Relay.Domain.Repositories;
using Relay.Domain.Enums;
using Relay.Domain.Services;

namespace Relay.Application.Agents.Commands;

public sealed record PlaygroundResult(PlaygroundResultStatus Status, string? Output = null, Guid? ActiveVersionId = null);

public sealed class RunAgentPlaygroundHandler(GetAgentHandler getAgent, IAgentRuntime runtime,
    IEnumerable<INativeToolDefinition> nativeTools, IToolRepository catalog, IApplicationContext context)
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

        var instructions = PlaygroundInstructions.Compose(version.Instructions);

        var userId = context.UserId ?? Guid.Empty;
        var allowedNames = (await catalog.ListAllowedNamesAsync(agent.Id, userId, ToolType.Native, token))
            .ToHashSet(StringComparer.Ordinal);
        IReadOnlyList<ToolDefinition> tools = nativeTools.Select(t => t.GetDefinition())
            .Where(t => allowedNames.Contains(t.Name))
            .Select(t => t with { Authorize = async ct => (await catalog.ListAllowedNamesAsync(agent.Id, userId, ToolType.Native, ct)).Contains(t.Name, StringComparer.Ordinal) })
            .ToArray();

        var result = await runtime.RunAsync(new(new AgentDefinition(agent.Name, instructions,
            version.Model, (float)version.Temperature), prompt, history, tools), token);

        return new(PlaygroundResultStatus.Completed, result.Output, version.Id);
    }
}
