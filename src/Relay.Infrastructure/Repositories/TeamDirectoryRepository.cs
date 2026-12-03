using Microsoft.EntityFrameworkCore;
using Z.EntityFramework.Plus;
using Relay.Domain.Repositories;
using Relay.Infrastructure.Persistence;

namespace Relay.Infrastructure.Repositories;

internal sealed class TeamDirectoryRepository(RelayDbContext context) : ITeamDirectoryRepository
{
    public async Task<TeamDirectoryResult> ListAsync(CancellationToken token)
    {
        var departments = context.Departments.AsNoTracking().OrderBy(d => d.Name).ThenBy(d => d.Id)
            .Select(d => new DepartmentSummary(d.Id, d.Name)).Future();
        var members = context.TeamMembers.AsNoTracking().OrderBy(m => m.Name).ThenBy(m => m.Id)
            .Select(m => new TeamMemberSummary(m.Id, m.Name, m.Icon, m.JobTitle, m.Description,
                m.AgentId, m.DepartmentId, m.ReportsToId, m.Status)).Future();
        return new TeamDirectoryResult(await departments.ToListAsync(token), await members.ToListAsync(token));
    }
}
