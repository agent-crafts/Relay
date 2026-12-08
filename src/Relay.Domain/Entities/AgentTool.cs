namespace Relay.Domain.Entities;

public sealed class AgentTool : Base
{
    private AgentTool(Guid toolId, Guid agentId)
    {
        if (toolId == Guid.Empty) throw new ArgumentException("Invalid tool ID.", nameof(toolId));
        if (agentId == Guid.Empty) throw new ArgumentException("Invalid agent ID.", nameof(agentId));
        ToolId = toolId;
        AgentId = agentId;
    }
    public Guid ToolId { get; private set; }
    public Guid AgentId { get; private set; }
    internal static AgentTool Create(Guid toolId, Guid agentId) => new(toolId, agentId);
}
