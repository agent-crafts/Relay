using YuMes.Domain.Entities;
using YuMes.Domain.Repositories;

namespace YuMes.Application.Projects.Queries;

public sealed class ListProjectsHandler(IProjectRepository projects)
{
    public Task<IReadOnlyList<ProjectSummary>> HandleAsync(CancellationToken token = default) =>
        projects.ListAsync(token);
}
