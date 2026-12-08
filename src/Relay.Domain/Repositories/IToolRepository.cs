using Relay.Domain.Entities;
using Relay.Domain.Enums;

namespace Relay.Domain.Repositories;

public interface IToolRepository : IGenericRepository<Tool>
{
    Task<IReadOnlyList<string>> ListAllowedNamesAsync(Guid agentId, Guid userId, ToolType type, CancellationToken token = default);
    Task<IReadOnlyList<Tool>> ListAsync(CancellationToken token);
    Task<Tool?> GetByNameAsync(string name, CancellationToken token = default);
    Task<Tool?> GetByNameIncludingDeletedAsync(string name, CancellationToken token = default);
}
