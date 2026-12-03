using Microsoft.EntityFrameworkCore;
using Relay.Domain.Repositories;
using Relay.Infrastructure.Persistence;

namespace Relay.Infrastructure.Repositories;

internal sealed class TeamDirectoryRepository(RelayDbContext context) : ITeamDirectoryRepository
{
    public async Task<TeamDirectorySnapshot> ListAsync(CancellationToken token)
    {
        var departments = await context.Departments.AsNoTracking().OrderBy(d => d.Name).ThenBy(d => d.Id)
            .Select(d => new DepartmentSummary(d.Id, d.Name)).ToListAsync(token);
        var members = await context.TeamMembers.AsNoTracking().OrderBy(m => m.Name).ThenBy(m => m.Id)
            .Select(m => new TeamMemberSummary(m.Id, m.Name, m.Icon, m.JobTitle, m.Description,
                m.AgentId, m.DepartmentId, m.ReportsToId, m.Status)).ToListAsync(token);
        return new TeamDirectorySnapshot(departments, members);
    }
}
