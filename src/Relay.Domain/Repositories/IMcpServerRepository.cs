using Relay.Domain.Entities;

namespace Relay.Domain.Repositories;

public interface IMcpServerRepository : IGenericRepository<McpServer>
{
    Task<McpServerCredential?> GetCredentialAsync(Guid id, CancellationToken token);
    Task<string?> GetEndpointAsync(Guid id, CancellationToken token);
    Task<IReadOnlyList<McpServer>> ListByStatusAsync(bool? enabled, CancellationToken token);
}
