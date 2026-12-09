using Microsoft.EntityFrameworkCore;
using Relay.Domain.Entities;
using Relay.Domain.Enums;
using Relay.Domain.Repositories;
using Relay.Infrastructure.Persistence;

namespace Relay.Infrastructure.Repositories;

internal sealed class ToolRepository(RelayDbContext context) : GenericRepository<Tool>(context), IToolRepository
{
    public async Task<IReadOnlyList<string>> ListAllowedNamesAsync(Guid agentId, Guid userId, ToolType type, CancellationToken token = default) =>
        await context.Tools
            .Where(t => t.Type == type && t.Status == ToolStatus.Active && t.Permissions.Any(p => p.AgentId == agentId)
                && context.Set<User>().Any(u => u.Id == userId && u.IsActive && t.UserPermissions.Any(p => p.Role == u.Role)))
            .Select(t => t.Name)
            .ToListAsync(token);

    public async Task<IReadOnlyList<Tool>> ListAsync(CancellationToken token) =>
        await context.Tools.Include(t => t.Permissions).Include(t => t.UserPermissions).AsSplitQuery().AsNoTracking().OrderBy(tool => tool.Name).ThenBy(tool => tool.Id).ToListAsync(token);

    public async Task<IReadOnlyList<Tool>> ListFilteredAsync(ToolType type, Guid? serverId, CancellationToken token)
    {
        if (type == ToolType.Mcp && serverId is null) return [];
        var query = context.Tools.Where(t => t.Type == type);
        if (type == ToolType.Mcp)
            query = query.Where(t => context.Set<McpTool>().Any(m => m.ToolId == t.Id && m.McpServerId == serverId));
        return await query.Include(t => t.Permissions).Include(t => t.UserPermissions)
            .AsSplitQuery().AsNoTracking().OrderBy(t => t.Name).ThenBy(t => t.Id).ToListAsync(token);
    }

    public override Task<Tool?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.Tools.Include(t => t.Permissions).Include(t => t.UserPermissions).AsSplitQuery().SingleOrDefaultAsync(tool => tool.Id == id, cancellationToken);

    public Task<Tool?> GetByNameAsync(string name, CancellationToken token = default) =>
        context.Tools.Include(t => t.Permissions).Include(t => t.UserPermissions).AsSplitQuery().SingleOrDefaultAsync(tool => EF.Property<string>(tool, "NormalizedName") == name.ToLowerInvariant(), token);

    public Task<Tool?> GetByNameIncludingDeletedAsync(string name, CancellationToken token = default) =>
        context.Tools.Include(t => t.Permissions).Include(t => t.UserPermissions).AsSplitQuery().IgnoreQueryFilters().SingleOrDefaultAsync(tool => EF.Property<string>(tool, "NormalizedName") == name.ToLowerInvariant(), token);
}
