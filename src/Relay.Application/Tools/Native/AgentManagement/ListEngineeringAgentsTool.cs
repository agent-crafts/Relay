using Relay.Agentic.Abstractions.Tools;
using Relay.Application.Agents.Queries;

namespace Relay.Application.Tools.Native.AgentManagement;

internal sealed class ListEngineeringAgentsTool(ListAgentsHandler listAgents) : IFunctionToolProvider
{
    public const string ToolName = "list_engineering_agents";

    public FunctionToolDefinition GetDefinition() => new FunctionToolDefinition(
        Name: ToolName,
        Description: "Lists configured Relay agents with their IDs, names, roles, descriptions and configuration status. Does not indicate duty or workload availability.",
        Handler: (Func<CancellationToken, Task<IReadOnlyList<EngineeringTeamMember>>>)ListEngineeringAgentsAsync);

    private async Task<IReadOnlyList<EngineeringTeamMember>> ListEngineeringAgentsAsync(CancellationToken token)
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
