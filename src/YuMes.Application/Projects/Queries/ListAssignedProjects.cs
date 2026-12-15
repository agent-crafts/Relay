using YuMes.Domain.Entities;
using YuMes.Domain.Repositories;

namespace YuMes.Application.Projects.Queries;

public sealed class ListAssignedProjectsHandler(IProjectRepository projects)
{
    public Task<IReadOnlyList<ProjectSummary>> HandleAsync(Guid userId, CancellationToken token = default) =>
        projects.ListAssignedAsync(userId, token);
}
