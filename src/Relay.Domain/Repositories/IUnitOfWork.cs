namespace Relay.Domain.Repositories;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken token = default);
    Task<TResult> ExecuteInTransactionAsync<TResult>(Func<CancellationToken, Task<TResult>> operation,
        Func<TResult, bool> succeeded, Func<PersistenceFailure, TResult> onFailure, CancellationToken token = default);
}

public enum PersistenceFailure { Conflict, DuplicateAgentName, DuplicateProjectMembership }
