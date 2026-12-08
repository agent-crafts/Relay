using Microsoft.EntityFrameworkCore;
using Relay.Domain.Entities;
using Relay.Domain.Enums;
using Relay.Domain.Repositories;
using Relay.Infrastructure.Persistence;

namespace Relay.Infrastructure.Repositories;

internal sealed class ToolRepository(RelayDbContext context) : GenericRepository<Tool>(context), IToolRepository
{
    public async Task<IReadOnlyList<string>> ListAllowedNamesAsync(Guid agentId, ToolType type, CancellationToken token = default) =>
        await context.Tools
            .Where(t => t.Type == type && t.Status == ToolStatus.Active && t.Permissions.Any(p => p.AgentId == agentId))
            .Select(t => t.Name)
            .ToListAsync(token);

    public async Task<IReadOnlyList<Tool>> ListAsync(CancellationToken token) =>
        await context.Tools.Include(t => t.Permissions).AsNoTracking().OrderBy(tool => tool.Name).ThenBy(tool => tool.Id).ToListAsync(token);

    public override Task<Tool?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.Tools.Include(t => t.Permissions).SingleOrDefaultAsync(tool => tool.Id == id, cancellationToken);

    public Task<Tool?> GetByNameAsync(string name, CancellationToken token = default) =>
        context.Tools.Include(t => t.Permissions).SingleOrDefaultAsync(tool => EF.Property<string>(tool, "NormalizedName") == name.ToLowerInvariant(), token);

    public Task<Tool?> GetByNameIncludingDeletedAsync(string name, CancellationToken token = default) =>
        context.Tools.Include(t => t.Permissions).IgnoreQueryFilters().SingleOrDefaultAsync(tool => EF.Property<string>(tool, "NormalizedName") == name.ToLowerInvariant(), token);
}
