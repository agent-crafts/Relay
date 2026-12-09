using Relay.Domain.Entities;

namespace Relay.Domain.Repositories;

public interface IMcpServerRepository : IGenericRepository<McpServer>
{
    Task<IReadOnlyList<McpServer>> ListByStatusAsync(bool? enabled, CancellationToken token);
}
