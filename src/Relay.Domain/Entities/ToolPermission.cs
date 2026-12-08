using Relay.Domain.Enums;
namespace Relay.Domain.Entities;

public sealed class ToolPermission : Base
{
    private ToolPermission(Guid toolId, AgentRole role)
    {
        if (toolId == Guid.Empty) throw new ArgumentException("Invalid tool ID.", nameof(toolId));
        if (!Enum.IsDefined(role)) throw new ArgumentOutOfRangeException(nameof(role));
        ToolId = toolId;
        Role = role;
    }
    public Guid ToolId { get; private set; }
    public AgentRole Role { get; private set; }
    internal static ToolPermission Create(Guid toolId, AgentRole role) => new(toolId, role);
}
