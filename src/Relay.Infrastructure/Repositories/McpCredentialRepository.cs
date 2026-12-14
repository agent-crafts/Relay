using Microsoft.EntityFrameworkCore;
using Relay.Domain.Entities;
using Relay.Domain.Repositories;
using Relay.Infrastructure.Persistence;

namespace Relay.Infrastructure.Repositories;

internal sealed class McpCredentialRepository(RelayDbContext context)
    : GenericRepository<McpCredential>(context), IMcpCredentialRepository
{
    public Task<McpCredential?> GetByServerIdAsync(Guid serverId, CancellationToken token) =>
        context.Set<McpCredential>().SingleOrDefaultAsync(x => x.McpServerId == serverId, token);

    public Task<McpCredential?> FindByServerIdAsync(Guid serverId, CancellationToken token) =>
        context.Set<McpCredential>().AsNoTracking().SingleOrDefaultAsync(x => x.McpServerId == serverId, token);
}
