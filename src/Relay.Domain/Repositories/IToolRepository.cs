using Relay.Domain.Entities;
using Relay.Domain.Enums;

namespace Relay.Domain.Repositories;

public interface IToolRepository : IGenericRepository<Tool>
{
    Task<IReadOnlyList<string>> ListAllowedNamesAsync(Guid agentId, Guid userId, ToolType type, CancellationToken token = default);
    Task<IReadOnlyList<Tool>> ListAsync(CancellationToken token);
    async Task<IReadOnlyList<Tool>> ListFilteredAsync(ToolType type, Guid? serverId, CancellationToken token)
    {
        if (type == ToolType.Mcp) throw new NotSupportedException("MCP server filtering requires a repository implementation.");
        return (await ListAsync(token)).Where(t => t.Type == type).ToArray();
    }
    Task<Tool?> GetByNameAsync(string name, CancellationToken token = default);
    Task<Tool?> GetByNameIncludingDeletedAsync(string name, CancellationToken token = default);
}
