using Relay.Domain.Repositories;

namespace Relay.Domain.Extensions;

public static class UnitOfWorkExtensions
{
    public static Task<TResult> ExecuteAsync<TResult>(this IUnitOfWork work, Func<CancellationToken, Task<TResult>> stage,
        TResult saved, Func<PersistenceFailure, TResult> failure, CancellationToken token) =>
        work.ExecuteInTransactionAsync(async ct =>
        {
            var result = await stage(ct);
            if (EqualityComparer<TResult>.Default.Equals(result, saved)) await work.SaveChangesAsync(ct);
            return result;
        }, result => EqualityComparer<TResult>.Default.Equals(result, saved), failure, token);
}
