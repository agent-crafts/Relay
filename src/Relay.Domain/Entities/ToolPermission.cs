using Relay.Domain.Enums;
namespace Relay.Domain.Entities;
public sealed class ToolPermission : Base
{
    private ToolPermission(Guid toolId, UserRole role)
    {
        if (toolId == Guid.Empty || !Enum.IsDefined(role)) throw new ArgumentException("Invalid permission.");
        ToolId = toolId;
        Role = role;
    }
    public Guid ToolId { get; private set; }
    public UserRole Role { get; private set; }
    internal static ToolPermission Create(Guid toolId, UserRole role) => new(toolId, role);
}
