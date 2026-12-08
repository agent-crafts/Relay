using Relay.Agentic.Abstractions.Tools;
using Relay.Domain.Enums;

namespace Relay.Application.Tools.Queries;

public sealed record ToolSummary(string Name, string Description, IReadOnlyList<AgentRole> AllowedRoles);

public sealed class ListToolsHandler(IEnumerable<INativeToolDefinition> providers)
{
    public IReadOnlyList<ToolSummary> Handle() => providers.Select(provider => provider.GetDefinition())
        .Select(tool => new ToolSummary(tool.Name, tool.Description,
            Enum.GetValues<AgentRole>().Where(role => ToolPermissions.IsAllowed(role, tool.Name)).ToArray()))
        .OrderBy(tool => tool.Name, StringComparer.Ordinal).ToArray();
}
