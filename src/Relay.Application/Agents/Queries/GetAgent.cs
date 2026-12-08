using Relay.Domain.Enums;
using Relay.Domain.Repositories;

namespace Relay.Application.Agents.Queries;

public sealed record AgentDetails(Guid Id, string Name, AgentRole Role, string? Description, AgentStatus Status,
    DateTimeOffset CreatedAtUtc, DateTimeOffset? UpdatedAtUtc, IReadOnlyList<AgentVersionDetails> Versions);

public sealed record AgentVersionDetails(Guid Id, int VersionNumber, AgentVersionStatus Status, string Instructions,
    string Model, decimal Temperature, bool HasConfiguredModel, bool CanActivate, DateTimeOffset? ActivatedAtUtc);

public sealed class GetAgentHandler(IAgentRepository agents)
{
    public async Task<AgentDetails?> HandleAsync(Guid id, CancellationToken token = default)
    {
        var agent = await agents.GetByIdAsync(id, token);
        return agent is null ? null : new(agent.Id, agent.Name, agent.Role, agent.Description, agent.Status,
            agent.CreatedAtUtc, agent.UpdatedAtUtc,
            agent.Versions.OrderByDescending(v => v.VersionNumber).Select(v => new AgentVersionDetails(v.Id, v.VersionNumber,
                v.Status, v.Instructions, v.Model, v.Temperature, v.HasConfiguredModel, agent.CanActivate(v), v.ActivatedAtUtc)).ToList().AsReadOnly());
    }
}