using Relay.Domain.Entities;
using Relay.Domain.Enums;
using Relay.Domain.Repositories;

namespace Relay.Application.Tools.Queries;

public sealed record ToolSummary(Guid Id, string Name, string DisplayName, string Description, ToolType Type, ToolStatus Status, IReadOnlyList<Guid> AssignedAgentIds, IReadOnlyList<UserRole> AllowedUserRoles, DateTimeOffset CreatedAtUtc = default, DateTimeOffset? UpdatedAtUtc = null, string? InputSchema = null)
{
    internal static ToolSummary From(Tool tool, bool includeSchema = false) => new(tool.Id, tool.Name, tool.DisplayName, tool.Description, tool.Type, tool.Status,
        tool.Permissions.Select(p => p.AgentId).OrderBy(id => id).ToArray(), tool.UserPermissions.Select(p => p.Role).OrderBy(role => role).ToArray(), tool.CreatedAtUtc, tool.UpdatedAtUtc, includeSchema ? tool.InputSchema : null);
}

public sealed class ListToolsHandler(IToolRepository repository)
{
    public async Task<IReadOnlyList<ToolSummary>> HandleFilteredAsync(ToolType type, Guid? serverId, CancellationToken token) =>
        (await repository.ListFilteredAsync(type, serverId, token)).Select(tool => ToolSummary.From(tool)).ToArray();

    public async Task<IReadOnlyList<ToolSummary>> HandleAsync(CancellationToken token = default) =>
        (await repository.ListAsync(token)).Select(tool => ToolSummary.From(tool)).ToArray();
}
