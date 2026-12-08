using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Npgsql;
using Relay.Domain.Repositories;

namespace Relay.Infrastructure.Persistence;

internal sealed class UnitOfWork(RelayDbContext context) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken token = default) => context.SaveChangesAsync(token);

    public async Task<TResult> ExecuteInTransactionAsync<TResult>(Func<CancellationToken, Task<TResult>> operation,
        Func<TResult, bool> succeeded, Func<PersistenceFailure, TResult> onFailure, CancellationToken token = default)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable, token);
        try
        {
            var result = await operation(token);
            if (succeeded(result)) await transaction.CommitAsync(token);
            else { await transaction.RollbackAsync(token); context.ChangeTracker.Clear(); }
            return result;
        }
        catch (Exception ex) when (Classify(ex) is not null)
        {
            // PostgreSQL may already have ended the transaction when COMMIT fails.
            if (transaction.GetDbTransaction().Connection is not null)
                await transaction.RollbackAsync(token);
            context.ChangeTracker.Clear();
            return onFailure(Classify(ex)!.Value);
        }
    }

    private static PersistenceFailure? Classify(Exception ex)
    {
        if (ex is DbUpdateConcurrencyException) return PersistenceFailure.Conflict;
        var pg = ex as PostgresException ?? ex.InnerException as PostgresException;
        return pg?.SqlState switch
        {
            PostgresErrorCodes.SerializationFailure or PostgresErrorCodes.ForeignKeyViolation => PersistenceFailure.Conflict,
            PostgresErrorCodes.UniqueViolation when pg.ConstraintName == "ux_agents_live_name" => PersistenceFailure.DuplicateAgentName,
            PostgresErrorCodes.UniqueViolation when pg.ConstraintName == "ux_project_members_project_user" => PersistenceFailure.DuplicateProjectMembership,
            PostgresErrorCodes.UniqueViolation when pg.ConstraintName is "ux_agent_versions_number" or "one_active_version_per_agent" => PersistenceFailure.Conflict,
            _ => null
        };
    }
}
