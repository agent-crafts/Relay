using Microsoft.EntityFrameworkCore;
using Relay.Domain.Entities;
using Z.EntityFramework.Plus;
using Relay.Domain.Repositories;
using Relay.Infrastructure.Persistence;

namespace Relay.Infrastructure.Repositories;

internal sealed class TeamDirectoryRepository(RelayDbContext context) : GenericRepository<TeamMember>(context), ITeamDirectoryRepository
{
    private IQueryable<TeamMember> Scoped => context.TeamMembers.Where(m => context.CurrentProjectId.HasValue && m.ProjectId == context.CurrentProjectId);

    public override Task<TeamMember?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Scoped.SingleOrDefaultAsync(m => m.Id == id, cancellationToken);

    public Task<string?> GetAdditionalInstructionsAsync(Guid id, CancellationToken token) =>
        Scoped.AsNoTracking().Where(m => m.Id == id).Select(m => m.AdditionalInstructions).SingleOrDefaultAsync(token);

    public async Task<TeamDirectoryResult> ListAsync(CancellationToken token)
    {
        var departments = context.Departments.AsNoTracking().OrderBy(d => d.Name).ThenBy(d => d.Id)
            .Select(d => new DepartmentSummary(d.Id, d.Name, d.Description)).Future();
        var members = Scoped.AsNoTracking().OrderBy(m => m.Name).ThenBy(m => m.Id)
            .Select(m => new TeamMemberSummary(m.Id, m.Name, m.Icon, context.Agents.IgnoreQueryFilters().Where(a => a.Id == m.AgentId).Select(a => a.Name).FirstOrDefault() ?? "Unknown agent", m.Description,
                m.AgentId, m.DepartmentId, m.ReportsToId, m.Status)).Future();
        return new TeamDirectoryResult(await departments.ToListAsync(token), await members.ToListAsync(token));
    }
    public Task<TeamMemberSaveResult> CreateAsync(TeamMember member, Guid? reportsToId, CancellationToken token) =>
        SaveMemberAsync(member, null, reportsToId, token);

    public Task<TeamMemberSaveResult> UpdateAsync(Guid id, TeamMember member, Guid? reportsToId, CancellationToken token) =>
        SaveMemberAsync(member, id, reportsToId, token);

    private async Task<TeamMemberSaveResult> SaveMemberAsync(TeamMember member, Guid? existingId, Guid? reportsToId, CancellationToken token)
    {
        if (context.CurrentProjectId is not Guid projectId) return TeamMemberSaveResult.NotFound;
        var agents = context.Agents.Where(a => a.Id == member.AgentId).Select(a => a.Id).Future();
        var departments = context.Departments.Where(d => d.Id == member.DepartmentId).Select(d => d.Id).Future();
        var hierarchy = Scoped.AsNoTracking().Select(m => new { m.Id, m.ReportsToId }).Future();
        if ((await agents.ToListAsync(token)).Count == 0) return TeamMemberSaveResult.InvalidAgent;
        if ((await departments.ToListAsync(token)).Count == 0) return TeamMemberSaveResult.InvalidDepartment;
        var lines = (await hierarchy.ToListAsync(token)).ToDictionary(m => m.Id, m => m.ReportsToId);
        var target = existingId is Guid id ? await Scoped.SingleOrDefaultAsync(m => m.Id == id, token) : member;
        if (target is null) return TeamMemberSaveResult.NotFound;
        try { target.SetReportingLine(reportsToId, lines); }
        catch (ArgumentException) { return TeamMemberSaveResult.InvalidReportingLine; }
        catch (InvalidOperationException) { return TeamMemberSaveResult.InvalidReportingLine; }
        if (existingId is null) { target.AssignProject(projectId); Add(target); }
        else target.Update(member.Name, member.Icon, member.AgentId, member.DepartmentId, member.Description, member.AdditionalInstructions);
        return TeamMemberSaveResult.Saved;
    }

    public async Task<TeamMemberSaveResult> DeleteAsync(Guid id, CancellationToken token)
    {
        var members = Scoped.Where(m => m.Id == id).Future();
        var reports = Scoped.Where(m => m.ReportsToId == id).DeferredAny().FutureValue();
        var member = (await members.ToListAsync(token)).SingleOrDefault();
        if (member is null) return TeamMemberSaveResult.NotFound;
        if (reports.Value) return TeamMemberSaveResult.HasReports;
        member.SoftDelete();
        return TeamMemberSaveResult.Saved;
    }
}
