using Relay.Application.Tools.Native.AgentManagement;
using Relay.Domain.Enums;

namespace Relay.Application.Tools.Native;

internal static class NativeToolPermissions
{
    private static readonly Dictionary<AgentRole, HashSet<string>> RoleTools = new()
    {
        [AgentRole.Architect] = new(StringComparer.Ordinal) { ListEngineeringAgentsTool.ToolName }
    };

    public static bool HasPermissions(AgentRole role) =>
        RoleTools.TryGetValue(role, out var tools) && tools.Count > 0;

    public static bool IsAllowed(AgentRole role, string toolName) =>
        RoleTools.TryGetValue(role, out var tools) && tools.Contains(toolName);
}
