using Relay.Domain.Repositories;

namespace Relay.IntegrationTests.Web;

internal sealed class TestUnitOfWork : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken token = default) => Task.FromResult(1);
    public Task<TResult> ExecuteInTransactionAsync<TResult>(Func<CancellationToken, Task<TResult>> operation, Func<TResult, bool> succeeded, Func<PersistenceFailure, TResult> onFailure, CancellationToken token = default) => operation(token);
}
