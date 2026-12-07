using Microsoft.EntityFrameworkCore;
using Relay.Domain.Entities;
using Relay.Domain.Repositories;
using Relay.Infrastructure.Persistence;
using Z.EntityFramework.Plus;

namespace Relay.Infrastructure.Repositories;

internal sealed class ProjectRepository(RelayDbContext context) : GenericRepository<Project>(context), IProjectRepository
{
    private IQueryable<ProjectSummary> Summaries(IQueryable<Project> projects) =>
        projects.AsNoTracking().OrderBy(p => p.Name).ThenBy(p => p.Id)
            .Select(p => new ProjectSummary(p.Id, p.Name, p.Description, p.LogoUrl));

    public async Task<IReadOnlyList<ProjectSummary>> ListAsync(CancellationToken token) =>
        await Summaries(context.Projects).ToListAsync(token);

    public async Task<IReadOnlyList<ProjectSummary>> ListAssignedAsync(Guid userId, CancellationToken token) =>
        await Summaries(context.Projects.Where(p => context.ProjectMembers.Any(m => m.ProjectId == p.Id && m.UserId == userId)
            && context.Users.Any(u => u.Id == userId && u.IsActive))).ToListAsync(token);

    public override Task<Project?> GetByIdAsync(Guid id, CancellationToken token = default) =>
        context.Projects.AsNoTracking().SingleOrDefaultAsync(p => p.Id == id, token);

    public Task<ProjectSaveResult> CreateAsync(Project project, CancellationToken token) =>
        StageAsync(() => { Add(project); return Task.FromResult(ProjectSaveResult.Saved); }, token);

    public Task<ProjectSaveResult> UpdateAsync(Guid id, string name, string? description, string? logoUrl, CancellationToken token) =>
        StageAsync(async () =>
        {
            var project = await SingleOrDefaultAsync(p => p.Id == id, token);
            if (project is null) return ProjectSaveResult.NotFound;
            project.Update(name, description, logoUrl);
            return ProjectSaveResult.Saved;
        }, token);

    public Task<ProjectSaveResult> DeleteAsync(Guid id, CancellationToken token) =>
        StageAsync(async () =>
        {
            var project = await SingleOrDefaultAsync(p => p.Id == id, token);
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
        StageAsync(async () =>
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
        StageAsync(async () =>
        {
            var projects = context.Projects.Where(p => p.Id == projectId).Future();
            var memberships = context.ProjectMembers.Where(m => m.ProjectId == projectId && m.UserId == userId).Future();
            if (!(await projects.ToListAsync(token)).Any()) return ProjectSaveResult.NotFound;
            var member = memberships.ToList().SingleOrDefault();
            if (member is null) return ProjectSaveResult.NotAssigned;
            context.ProjectMembers.Remove(member);
            return ProjectSaveResult.Saved;
        }, token);

    private static Task<ProjectSaveResult> StageAsync(Func<Task<ProjectSaveResult>> action, CancellationToken token) => action();
}
