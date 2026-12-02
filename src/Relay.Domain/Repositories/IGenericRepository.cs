using System.Linq.Expressions;
using Relay.Domain.Entities;

namespace Relay.Domain.Repositories;

/// <summary>Entity writes are staged until SaveChangesAsync commits the current scope.</summary>
public interface IGenericRepository<TEntity> where TEntity : Base
{
    Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<TEntity?> SingleOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TEntity>> ListAsync(int skip = 0, int take = 50, CancellationToken cancellationToken = default);
    void Add(TEntity entity);
    void Update(TEntity entity);
    void Remove(TEntity entity);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}