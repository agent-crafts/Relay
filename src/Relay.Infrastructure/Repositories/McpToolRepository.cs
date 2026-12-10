using Microsoft.EntityFrameworkCore;
using Relay.Domain.Entities;
using Relay.Domain.Repositories;
using Relay.Infrastructure.Persistence;

namespace Relay.Infrastructure.Repositories;

internal sealed class McpToolRepository(RelayDbContext context) : GenericRepository<McpTool>(context), IMcpToolRepository
{
    public async Task<IReadOnlyList<(McpTool RemoteTool, Tool Detail)>> ListCatalogByServerIdAsync(Guid serverId, CancellationToken token = default)
    {
        var rows = await (from remote in context.McpTools.AsNoTracking()
                          join tool in context.Tools.AsNoTracking() on remote.ToolId equals tool.Id
                          where remote.McpServerId == serverId && tool.Type == Relay.Domain.Enums.ToolType.Mcp
                          orderby remote.RemoteName, remote.Id
                          select new { RemoteTool = remote, Detail = tool }).ToListAsync(token);
        return rows.Select(row => (row.RemoteTool, row.Detail)).ToArray();
    }

    public Task<McpTool?> GetByToolIdAsync(Guid toolId, CancellationToken token = default) =>
        context.McpTools.SingleOrDefaultAsync(tool => tool.ToolId == toolId, token);

    public async Task<IReadOnlyList<McpTool>> ListByServerIdAsync(Guid serverId, CancellationToken token = default) =>
        await context.McpTools.AsNoTracking().Where(tool => tool.McpServerId == serverId)
            .OrderBy(tool => tool.RemoteName).ThenBy(tool => tool.Id).ToListAsync(token);
}
