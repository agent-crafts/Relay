using Relay.Domain.Entities;

namespace Relay.Domain.Repositories;

public interface IToolRepository : IGenericRepository<Tool>
{
    Task<IReadOnlyList<Tool>> ListAsync(CancellationToken token);
    Task<Tool?> GetByNameAsync(string name, CancellationToken token = default);
    Task<Tool?> GetByNameIncludingDeletedAsync(string name, CancellationToken token = default);
}
