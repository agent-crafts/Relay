using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Relay.Domain.Entities;
using Relay.Domain.Repositories;
using Relay.Infrastructure.Persistence;

namespace Relay.Infrastructure.Repositories;

internal class GenericRepository<TEntity>(RelayDbContext context) : IGenericRepository<TEntity>
    where TEntity : Base
{
    private readonly DbSet<TEntity> entities = context.Set<TEntity>();

    public Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        entities.FindAsync([id], cancellationToken).AsTask();

    public Task<TEntity?> SingleOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default) =>
        entities.SingleOrDefaultAsync(predicate, cancellationToken);

    public async Task<IReadOnlyList<TEntity>> ListAsync(int skip = 0, int take = 50, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(skip);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(take);
        return await entities.AsNoTracking().OrderBy(e => e.Id).Skip(skip).Take(take).ToListAsync(cancellationToken);
    }

    public void Add(TEntity entity) => entities.Add(entity);
    public void Update(TEntity entity) => entities.Update(entity);
    public void Remove(TEntity entity) => entities.Remove(entity);
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => context.SaveChangesAsync(cancellationToken);
}