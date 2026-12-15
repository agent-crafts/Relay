using YuMes.Application.Agents.Enums;
using YuMes.Application.Agents.Playground;
using YuMes.Agentic.Abstractions.Core;
using YuMes.Application.Tools;
using YuMes.Application.Agents.Queries;
using YuMes.Domain.Enums;
using YuMes.Domain.Services;

namespace YuMes.Application.Agents.Commands;

public sealed record PlaygroundResult(PlaygroundResultStatus Status, string? Output = null, Guid? ActiveVersionId = null);

public sealed class RunAgentPlaygroundHandler(GetAgentHandler getAgent, IAgentRunner runtime,
    AuthorizedToolProvider toolProvider, IApplicationContext context)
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
        var tools = await toolProvider.ResolveAsync(agent.Id, userId, token);

        var result = await runtime.RunAsync(new AgentRunRequest
        {
            Agent = new AgentDefinition(agent.Name, instructions, version.Model, (float)version.Temperature),
            Input = prompt,
            History = history,
            Tools = tools
        }, token);

        return new(PlaygroundResultStatus.Completed, result.Output, version.Id);
    }
}
