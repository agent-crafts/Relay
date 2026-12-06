using Microsoft.EntityFrameworkCore;
using Npgsql;
using Relay.Domain.Entities;
using Relay.Domain.Enums;
using Relay.Domain.Repositories;
using Relay.Infrastructure.Persistence;

namespace Relay.Infrastructure.Repositories;

internal sealed class AgentRepository(RelayDbContext context) : IAgentRepository
{
    public async Task<IReadOnlyList<AgentSummary>> ListAsync(CancellationToken token) =>
        await context.Agents.AsNoTracking().OrderBy(a => a.Name).ThenBy(a => a.Id)
            .Select(a => new AgentSummary(a.Id, a.Name, a.Role, a.Status,
                a.Versions.Where(v => v.Status == AgentVersionStatus.Active).Select(v => (int?)v.VersionNumber).FirstOrDefault(),
                a.Versions.Where(v => v.Status == AgentVersionStatus.Active).Select(v => v.Model).FirstOrDefault(), a.Description))
            .ToListAsync(token);

    public Task<Agent?> GetAsync(Guid id, CancellationToken token) =>
        context.Agents.Include(a => a.Versions).SingleOrDefaultAsync(a => a.Id == id, token);

    public Task<AgentSaveResult> AddAsync(Agent agent, CancellationToken token)
    {
        context.Agents.Add(agent);
        return TrySaveChangesAsync(token);
    }

    public async Task<AgentSaveResult> TrySaveChangesAsync(CancellationToken token)
    {
        try
        {
            await context.SaveChangesAsync(token);
            return AgentSaveResult.Saved;
        }
        catch (DbUpdateConcurrencyException)
        {
            return AgentSaveResult.Conflict;
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            var constraint = ((PostgresException)ex.InnerException).ConstraintName;
            if (constraint == "ux_agents_live_name") return AgentSaveResult.DuplicateName;
            if (constraint is "ux_agent_versions_number" or "one_active_version_per_agent") return AgentSaveResult.Conflict;
            throw;
        }
    }

    public async Task<AgentSaveResult> SaveActivationAsync(AgentVersion? previous, CancellationToken token)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(token);
        if (previous is not null)
        {
            // Release the partial unique index entry before writing the replacement.
            var changed = await context.AgentVersions.Where(v => v.Id == previous.Id && v.Status == AgentVersionStatus.Active)
                .ExecuteUpdateAsync(set => set.SetProperty(v => v.Status, AgentVersionStatus.Archived)
                    .SetProperty(v => v.UpdatedAtUtc, previous.UpdatedAtUtc), token);
            if (changed != 1) return AgentSaveResult.Conflict;
            context.Entry(previous).State = EntityState.Unchanged;
        }
        var result = await TrySaveChangesAsync(token);
        if (result == AgentSaveResult.Saved) await transaction.CommitAsync(token);
        return result;
    }
}