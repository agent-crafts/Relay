using Relay.Agentic.Abstractions.Tools;
using Relay.Application.Agents.Queries;

namespace Relay.Application.Agents.NativeTools;

internal sealed class EngineeringTeamTool(ListAgentsHandler listAgents) : INativeToolDefinition
{
    public const string ToolName = "get_engineering_team";

    public NativeToolDefinition GetDefinition() => new(
        Name: ToolName,
        Description: "Lists configured Relay agents with their IDs, names, roles, descriptions and configuration status. Does not indicate duty or workload availability.",
        Handler: (Func<CancellationToken, Task<IReadOnlyList<EngineeringTeamMember>>>)GetEngineeringTeamAsync);

    private async Task<IReadOnlyList<EngineeringTeamMember>> GetEngineeringTeamAsync(CancellationToken token)
    {
        var agents = await listAgents.HandleAsync(token);

        return agents.Select(agent => new EngineeringTeamMember(
            agent.Id,
            agent.Name,
            agent.Role.ToString(),
            agent.Description,
            agent.Status.ToString())).ToArray();
    }
}

internal sealed record EngineeringTeamMember(Guid Id, string Name, string Role, string? Description, string Status);
