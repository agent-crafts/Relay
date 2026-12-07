using System.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Relay.Domain.Entities;
using Relay.Domain.Repositories;
using Relay.Infrastructure.Persistence;
using Z.EntityFramework.Plus;

namespace Relay.Infrastructure.Repositories;

internal sealed class ProjectRepository(RelayDbContext context) : IProjectRepository
{
    private IQueryable<ProjectSummary> Summaries(IQueryable<Project> projects) =>
        projects.AsNoTracking().OrderBy(p => p.Name).ThenBy(p => p.Id)
            .Select(p => new ProjectSummary(p.Id, p.Name, p.Description, p.LogoUrl));

    public async Task<IReadOnlyList<ProjectSummary>> ListAsync(CancellationToken token) =>
        await Summaries(context.Projects).ToListAsync(token);

    public async Task<IReadOnlyList<ProjectSummary>> ListAssignedAsync(Guid userId, CancellationToken token) =>
        await Summaries(context.Projects.Where(p => context.ProjectMembers.Any(m => m.ProjectId == p.Id && m.UserId == userId)
            && context.Users.Any(u => u.Id == userId && u.IsActive))).ToListAsync(token);

    public Task<Project?> GetAsync(Guid id, CancellationToken token) =>
        context.Projects.AsNoTracking().SingleOrDefaultAsync(p => p.Id == id, token);

    public Task<ProjectSaveResult> CreateAsync(Project project, CancellationToken token) =>
        WriteAsync(() => { context.Projects.Add(project); return Task.FromResult(ProjectSaveResult.Saved); }, token);

    public Task<ProjectSaveResult> UpdateAsync(Guid id, string name, string? description, string? logoUrl, CancellationToken token) =>
        WriteAsync(async () =>
        {
            var project = await context.Projects.SingleOrDefaultAsync(p => p.Id == id, token);
            if (project is null) return ProjectSaveResult.NotFound;
            project.Update(name, description, logoUrl);
            return ProjectSaveResult.Saved;
        }, token);

    public Task<ProjectSaveResult> DeleteAsync(Guid id, CancellationToken token) =>
        WriteAsync(async () =>
        {
            var project = await context.Projects.SingleOrDefaultAsync(p => p.Id == id, token);
            if (project is null) return ProjectSaveResult.NotFound;
            project.SoftDelete();
            return ProjectSaveResult.Saved;
        }, token);

    public async Task<IReadOnlyList<ProjectMemberSummary>> ListMembersAsync(Guid projectId, CancellationToken token) =>
        await (from m in context.ProjectMembers.AsNoTracking()
               join p in context.Projects on m.ProjectId equals p.Id
               join u in context.Users on m.UserId equals u.Id
               where p.Id == projectId
               orderby u.DisplayName, u.Id
               select new ProjectMemberSummary(u.Id, u.DisplayName, u.Email)).ToListAsync(token);

    public Task<bool> IsAssignedAsync(Guid projectId, Guid userId, CancellationToken token) =>
        context.ProjectMembers.AnyAsync(m => m.ProjectId == projectId && m.UserId == userId
            && context.Projects.Any(p => p.Id == projectId)
            && context.Users.Any(u => u.Id == userId && u.IsActive), token);

    public Task<ProjectSaveResult> AssignMemberAsync(Guid projectId, Guid userId, CancellationToken token) =>
        WriteAsync(async () =>
        {
            var projects = context.Projects.Where(p => p.Id == projectId).Future();
            var users = context.Users.Where(u => u.Id == userId).Future();
            var memberships = context.ProjectMembers.Where(m => m.ProjectId == projectId && m.UserId == userId).Future();
            if (!(await projects.ToListAsync(token)).Any()) return ProjectSaveResult.NotFound;
            var user = users.ToList().SingleOrDefault();
            if (user is null) return ProjectSaveResult.UserNotFound;
            if (!user.IsActive) return ProjectSaveResult.InactiveUser;
            if (memberships.ToList().Any()) return ProjectSaveResult.AlreadyAssigned;
            context.ProjectMembers.Add(ProjectMember.Create(projectId, userId));
            return ProjectSaveResult.Saved;
        }, token);

    public Task<ProjectSaveResult> RemoveMemberAsync(Guid projectId, Guid userId, CancellationToken token) =>
        WriteAsync(async () =>
        {
            var projects = context.Projects.Where(p => p.Id == projectId).Future();
            var memberships = context.ProjectMembers.Where(m => m.ProjectId == projectId && m.UserId == userId).Future();
            if (!(await projects.ToListAsync(token)).Any()) return ProjectSaveResult.NotFound;
            var member = memberships.ToList().SingleOrDefault();
            if (member is null) return ProjectSaveResult.NotAssigned;
            context.ProjectMembers.Remove(member);
            return ProjectSaveResult.Saved;
        }, token);

    private async Task<ProjectSaveResult> WriteAsync(Func<Task<ProjectSaveResult>> action, CancellationToken token)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable, token);
        try
        {
            var result = await action();
            if (result != ProjectSaveResult.Saved) return result;
            await context.SaveChangesAsync(token);
            await transaction.CommitAsync(token);
            return result;
        }
        catch (DbUpdateConcurrencyException) { return ProjectSaveResult.Conflict; }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.SerializationFailure) { return ProjectSaveResult.Conflict; }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "ux_project_members_project_user" }) { return ProjectSaveResult.AlreadyAssigned; }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation or PostgresErrorCodes.SerializationFailure }) { return ProjectSaveResult.Conflict; }
    }
}
