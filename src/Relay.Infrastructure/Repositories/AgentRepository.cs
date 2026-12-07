using Microsoft.EntityFrameworkCore;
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
                a.Versions.Where(v => v.Status == AgentVersionStatus.Active).Select(v => v.Model).FirstOrDefault()))
            .ToListAsync(token);

    public Task<Agent?> GetAsync(Guid id, CancellationToken token) =>
        context.Agents.Include(a => a.Versions).SingleOrDefaultAsync(a => a.Id == id, token);

    public void Add(Agent agent) => context.Agents.Add(agent);

    public async Task<bool> ArchiveActiveVersionAsync(AgentVersion? previous, CancellationToken token)
    {
        if (previous is null) return true;
        var changed = await context.AgentVersions.Where(v => v.Id == previous.Id && v.Status == AgentVersionStatus.Active)
            .ExecuteUpdateAsync(set => set.SetProperty(v => v.Status, AgentVersionStatus.Archived)
                .SetProperty(v => v.UpdatedAtUtc, previous.UpdatedAtUtc)
                .SetProperty(v => v.UpdatedBy, context.CurrentUserId), token);
        if (changed != 1) return false;
        await context.Entry(previous).ReloadAsync(token);
        return true;
    }
}
