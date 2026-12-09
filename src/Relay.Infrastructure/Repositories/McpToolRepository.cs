using Microsoft.EntityFrameworkCore;
using Relay.Domain.Entities;
using Relay.Domain.Repositories;
using Relay.Infrastructure.Persistence;

namespace Relay.Infrastructure.Repositories;

internal sealed class McpToolRepository(RelayDbContext context) : GenericRepository<McpTool>(context), IMcpToolRepository
{
    public Task<McpTool?> GetByToolIdAsync(Guid toolId, CancellationToken token = default) =>
        context.McpTools.SingleOrDefaultAsync(tool => tool.ToolId == toolId, token);

    public async Task<IReadOnlyList<McpTool>> ListByServerIdAsync(Guid serverId, CancellationToken token = default) =>
        await context.McpTools.AsNoTracking().Where(tool => tool.McpServerId == serverId)
            .OrderBy(tool => tool.RemoteName).ThenBy(tool => tool.Id).ToListAsync(token);
}
