using Microsoft.EntityFrameworkCore;
using Relay.Domain.Entities;
using Relay.Domain.Repositories;
using Relay.Infrastructure.Persistence;

namespace Relay.Infrastructure.Repositories;

internal sealed class McpServerRepository(RelayDbContext context) : GenericRepository<McpServer>(context), IMcpServerRepository
{
    public Task<string?> GetEndpointAsync(Guid id, CancellationToken token) =>
        context.Set<McpServer>()
            .Where(server => server.Id == id)
            .Select(server => server.Endpoint)
            .SingleOrDefaultAsync(token);

    public async Task<IReadOnlyList<McpServer>> ListByStatusAsync(bool? enabled, CancellationToken token)
    {
        var query = context.Set<McpServer>().AsNoTracking();
        if (enabled.HasValue) query = query.Where(server => server.IsEnabled == enabled.Value);
        return await query.OrderBy(server => server.Id).Take(100).ToListAsync(token);
    }
}
