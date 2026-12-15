using Microsoft.EntityFrameworkCore;
using Relay.Domain.Entities;
using Relay.Domain.Repositories;
using Relay.Infrastructure.Persistence;

namespace Relay.Infrastructure.Repositories;

internal sealed class McpServerRepository(RelayDbContext context, IDbContextFactory<RelayDbContext> factory) : GenericRepository<McpServer>(context), IMcpServerRepository
{
    public async Task<McpServerCredential?> GetCredentialAsync(Guid id, CancellationToken token)
    {
        await using var readContext = await factory.CreateDbContextAsync(token);
        return await readContext.Set<McpServer>()
            .AsNoTracking()
            .Where(server => server.Id == id)
            .Select(server => new McpServerCredential(
                server.Endpoint,
                server.AuthenticationType,
                server.ProtectedCredential,
                server.ExpiresAtUtc))
            .SingleOrDefaultAsync(token);
    }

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
