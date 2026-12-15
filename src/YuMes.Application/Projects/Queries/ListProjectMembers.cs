using YuMes.Domain.Entities;
using YuMes.Domain.Repositories;

namespace YuMes.Application.Projects.Queries;

public sealed class ListProjectMembersHandler(IProjectRepository projects)
{
    public Task<IReadOnlyList<ProjectMemberSummary>> HandleAsync(Guid projectId, CancellationToken token = default) =>
        projects.ListMembersAsync(projectId, token);
}
