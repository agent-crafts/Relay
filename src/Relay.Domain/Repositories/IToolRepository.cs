using Relay.Domain.Entities;
using Relay.Domain.Enums;

namespace Relay.Domain.Repositories;

public sealed record AuthorizedTool(Guid Id, string Name, string Description, ToolType Type, string? Endpoint = null, string? RemoteName = null);

public interface IToolRepository : IGenericRepository<Tool>
{
    Task<IReadOnlyList<AuthorizedTool>> ListAuthorizedAsync(Guid agentId, Guid userId, CancellationToken token = default);
    async Task<bool> IsAuthorizedAsync(AuthorizedTool tool, Guid agentId, Guid userId, CancellationToken token = default) =>
        (await ListAuthorizedAsync(agentId, userId, token)).Contains(tool);
    Task<IReadOnlyList<string>> ListAllowedNamesAsync(Guid agentId, Guid userId, ToolType type, CancellationToken token = default);
    Task<IReadOnlyList<Tool>> ListAsync(CancellationToken token);
    async Task<IReadOnlyList<Tool>> ListFilteredAsync(ToolType type, Guid? serverId, CancellationToken token)
    {
        if (type == ToolType.Mcp) throw new NotSupportedException("MCP server filtering requires a repository implementation.");
        return (await ListAsync(token)).Where(t => t.Type == type).ToArray();
    }
    Task<Tool?> GetNativeByNameIncludingDeletedAsync(string name, CancellationToken token = default);
}
