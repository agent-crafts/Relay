using Relay.Domain.Entities;

namespace Relay.Domain.Repositories;

public interface IMcpCredentialRepository : IGenericRepository<McpCredential>
{
    Task<McpCredential?> GetByServerIdAsync(Guid serverId, CancellationToken token);
    Task<McpCredential?> FindByServerIdAsync(Guid serverId, CancellationToken token);
}
