using YuMes.Domain.Entities;
using YuMes.Domain.Repositories;

namespace YuMes.Application.Projects.Queries;

public sealed class GetProjectHandler(IProjectRepository projects)
{
    public Task<Project?> HandleAsync(Guid id, CancellationToken token = default) =>
        projects.GetByIdAsync(id, token);
}
