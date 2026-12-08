using System.Linq.Expressions;
using Relay.Domain.Entities;
using Relay.Domain.Repositories;

namespace Relay.IntegrationTests.Web;

internal sealed class TestProjects : IProjectRepository
{
    private static readonly ProjectSummary Project = new(Guid.Parse("11111111-1111-1111-1111-111111111111"), "Test project", null, null);
    public Task<IReadOnlyList<ProjectSummary>> ListAsync(CancellationToken token) => Task.FromResult<IReadOnlyList<ProjectSummary>>([Project]);
    public Task<IReadOnlyList<ProjectSummary>> ListAssignedAsync(Guid userId, CancellationToken token) => ListAsync(token);
    public Task<Project?> GetByIdAsync(Guid id, CancellationToken token = default) => throw new NotSupportedException();
    public Task<Project?> SingleOrDefaultAsync(Expression<Func<Project, bool>> predicate, CancellationToken token = default) => throw new NotSupportedException();
    public Task<IReadOnlyList<Project>> ListAsync(int skip = 0, int take = 50, CancellationToken token = default) => throw new NotSupportedException();
    public void Add(Project entity) => throw new NotSupportedException();
    public void Update(Project entity) => throw new NotSupportedException();
    public void Remove(Project entity) => throw new NotSupportedException();
    public Task<ProjectSaveResult> CreateAsync(Project project, CancellationToken token) => throw new NotSupportedException();
    public Task<ProjectSaveResult> UpdateAsync(Guid id, string name, string? description, string? logoUrl, CancellationToken token) => throw new NotSupportedException();
    public Task<ProjectSaveResult> DeleteAsync(Guid id, CancellationToken token) => throw new NotSupportedException();
    public Task<IReadOnlyList<ProjectMemberSummary>> ListMembersAsync(Guid projectId, CancellationToken token) => throw new NotSupportedException();
    public Task<bool> IsAssignedAsync(Guid projectId, Guid userId, CancellationToken token) => Task.FromResult(projectId == Project.Id);
    public Task<ProjectSaveResult> AssignMemberAsync(Guid projectId, Guid userId, CancellationToken token) => throw new NotSupportedException();
    public Task<ProjectSaveResult> RemoveMemberAsync(Guid projectId, Guid userId, CancellationToken token) => throw new NotSupportedException();
}
