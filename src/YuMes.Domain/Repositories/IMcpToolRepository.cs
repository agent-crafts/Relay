using Relay.Domain.Entities;

namespace Relay.Domain.Repositories;

public interface IMcpToolRepository : IGenericRepository<McpTool>
{
    Task<IReadOnlyList<(McpTool RemoteTool, Tool Detail)>> ListCatalogByServerIdAsync(Guid serverId, CancellationToken token = default);
    Task<McpTool?> GetByToolIdAsync(Guid toolId, CancellationToken token = default);
    Task<IReadOnlyList<McpTool>> ListByServerIdAsync(Guid serverId, CancellationToken token = default);
}
