using System.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Relay.Domain.Entities;
using Z.EntityFramework.Plus;
using Relay.Domain.Repositories;
using Relay.Infrastructure.Persistence;

namespace Relay.Infrastructure.Repositories;

internal sealed class TeamDirectoryRepository(RelayDbContext context) : ITeamDirectoryRepository
{
    public Task<string?> GetAdditionalInstructionsAsync(Guid id, CancellationToken token) =>
        context.TeamMembers.AsNoTracking().Where(m => m.Id == id).Select(m => m.AdditionalInstructions).SingleOrDefaultAsync(token);

    public async Task<TeamDirectoryResult> ListAsync(CancellationToken token)
    {
        var departments = context.Departments.AsNoTracking().OrderBy(d => d.Name).ThenBy(d => d.Id)
            .Select(d => new DepartmentSummary(d.Id, d.Name)).Future();
        var members = context.TeamMembers.AsNoTracking().OrderBy(m => m.Name).ThenBy(m => m.Id)
            .Select(m => new TeamMemberSummary(m.Id, m.Name, m.Icon, m.JobTitle, m.Description,
                m.AgentId, m.DepartmentId, m.ReportsToId, m.Status)).Future();
        return new TeamDirectoryResult(await departments.ToListAsync(token), await members.ToListAsync(token));
    }
    public Task<TeamMemberSaveResult> SaveMemberAsync(TeamMember member, Guid? existingId, Guid? reportsToId, CancellationToken token) =>
        WriteAsync(async () =>
        {
            var agents = context.Agents.Where(a => a.Id == member.AgentId).Select(a => a.Id).Future();
            var departments = context.Departments.Where(d => d.Id == member.DepartmentId).Select(d => d.Id).Future();
            var hierarchy = context.TeamMembers.AsNoTracking().Select(m => new { m.Id, m.ReportsToId }).Future();
            if ((await agents.ToListAsync(token)).Count == 0) return TeamMemberSaveResult.InvalidAgent;
            if ((await departments.ToListAsync(token)).Count == 0) return TeamMemberSaveResult.InvalidDepartment;
            var lines = (await hierarchy.ToListAsync(token)).ToDictionary(m => m.Id, m => m.ReportsToId);
            var target = existingId is Guid id ? await context.TeamMembers.SingleOrDefaultAsync(m => m.Id == id, token) : member;
            if (target is null) return TeamMemberSaveResult.NotFound;
            try { target.SetReportingLine(reportsToId, lines); }
            catch (ArgumentException) { return TeamMemberSaveResult.InvalidReportingLine; }
            catch (InvalidOperationException) { return TeamMemberSaveResult.InvalidReportingLine; }
            if (existingId is null) context.TeamMembers.Add(target);
            else target.Update(member.Name, member.Icon, member.JobTitle, member.AgentId, member.DepartmentId, member.Description, member.AdditionalInstructions);
            return TeamMemberSaveResult.Saved;
        }, token);

    public Task<TeamMemberSaveResult> DeleteMemberAsync(Guid id, CancellationToken token) =>
        WriteAsync(async () =>
        {
            var members = context.TeamMembers.Where(m => m.Id == id).Future();
            var reports = context.TeamMembers.Where(m => m.ReportsToId == id).DeferredAny().FutureValue();
            var member = (await members.ToListAsync(token)).SingleOrDefault();
            if (member is null) return TeamMemberSaveResult.NotFound;
            if (reports.Value) return TeamMemberSaveResult.HasReports;
            member.SoftDelete();
            return TeamMemberSaveResult.Saved;
        }, token);

    public Task<DepartmentSaveResult> SaveDepartmentAsync(Department department, Guid? existingId, CancellationToken token) =>
        WriteDepartmentAsync(async () =>
        {
            if (existingId is Guid id)
            {
                var existing = await context.Departments.SingleOrDefaultAsync(d => d.Id == id, token);
                if (existing is null) return DepartmentSaveResult.NotFound;
                existing.Rename(department.Name);
            }
            else context.Departments.Add(department);
            return DepartmentSaveResult.Saved;
        }, token);

    public Task<DepartmentSaveResult> DeleteDepartmentAsync(Guid id, CancellationToken token) =>
        WriteDepartmentAsync(async () =>
        {
            var departments = context.Departments.Where(d => d.Id == id).Future();
            var members = context.TeamMembers.Where(m => m.DepartmentId == id).DeferredAny().FutureValue();
            var department = (await departments.ToListAsync(token)).SingleOrDefault();
            if (department is null) return DepartmentSaveResult.NotFound;
            if (members.Value) return DepartmentSaveResult.HasMembers;
            department.SoftDelete();
            return DepartmentSaveResult.Saved;
        }, token);

    private async Task<DepartmentSaveResult> WriteDepartmentAsync(Func<Task<DepartmentSaveResult>> action, CancellationToken token)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable, token);
        try
        {
            var result = await action();
            if (result != DepartmentSaveResult.Saved) return result;
            await context.SaveChangesAsync(token);
            await transaction.CommitAsync(token);
            return result;
        }
        catch (DbUpdateConcurrencyException) { return DepartmentSaveResult.Conflict; }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.SerializationFailure) { return DepartmentSaveResult.Conflict; }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation or PostgresErrorCodes.SerializationFailure }) { return DepartmentSaveResult.Conflict; }
    }

    private async Task<TeamMemberSaveResult> WriteAsync(Func<Task<TeamMemberSaveResult>> action, CancellationToken token)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable, token);
        try
        {
            var result = await action();
            if (result != TeamMemberSaveResult.Saved) return result;
            await context.SaveChangesAsync(token);
            await transaction.CommitAsync(token);
            return result;
        }
        catch (DbUpdateConcurrencyException) { return TeamMemberSaveResult.Conflict; }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.SerializationFailure) { return TeamMemberSaveResult.Conflict; }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.SerializationFailure or PostgresErrorCodes.ForeignKeyViolation }) { return TeamMemberSaveResult.Conflict; }
    }
}
