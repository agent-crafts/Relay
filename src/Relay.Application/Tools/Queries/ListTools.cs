using Relay.Domain.Entities;
using Relay.Domain.Enums;
using Relay.Domain.Repositories;

namespace Relay.Application.Tools.Queries;

public sealed record ToolSummary(Guid Id, string Name, string DisplayName, string Description, ToolType Type, ToolStatus Status, IReadOnlyList<AgentRole> AllowedRoles)
{
    internal static ToolSummary From(Tool tool) => new(tool.Id, tool.Name, tool.DisplayName, tool.Description, tool.Type, tool.Status,
        tool.Type == ToolType.Native
            ? Enum.GetValues<AgentRole>().Where(role => ToolPermissions.IsAllowed(role, tool.Name)).ToArray()
            : []);
}

public sealed class ListToolsHandler(IToolRepository repository)
{
    public async Task<IReadOnlyList<ToolSummary>> HandleAsync(CancellationToken token = default) =>
        (await repository.ListAsync(token)).Select(ToolSummary.From).ToArray();
}
