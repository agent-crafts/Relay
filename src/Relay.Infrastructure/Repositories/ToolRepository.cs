using Microsoft.EntityFrameworkCore;
using Relay.Domain.Entities;
using Relay.Domain.Repositories;
using Relay.Infrastructure.Persistence;

namespace Relay.Infrastructure.Repositories;

internal sealed class ToolRepository(RelayDbContext context) : GenericRepository<Tool>(context), IToolRepository
{
    public async Task<IReadOnlyList<Tool>> ListAsync(CancellationToken token) =>
        await context.Tools.AsNoTracking().OrderBy(tool => tool.Name).ThenBy(tool => tool.Id).ToListAsync(token);

    public override Task<Tool?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        context.Tools.SingleOrDefaultAsync(tool => tool.Id == id, cancellationToken);

    public Task<Tool?> GetByNameAsync(string name, CancellationToken token = default) =>
        context.Tools.SingleOrDefaultAsync(tool => EF.Property<string>(tool, "NormalizedName") == name.ToLowerInvariant(), token);

    public Task<Tool?> GetByNameIncludingDeletedAsync(string name, CancellationToken token = default) =>
        context.Tools.IgnoreQueryFilters().SingleOrDefaultAsync(tool => EF.Property<string>(tool, "NormalizedName") == name.ToLowerInvariant(), token);
}
