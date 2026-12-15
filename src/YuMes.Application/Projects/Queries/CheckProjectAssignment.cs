using YuMes.Domain.Entities;
using YuMes.Domain.Repositories;

namespace YuMes.Application.Projects.Queries;

public sealed class CheckProjectAssignmentHandler(IProjectRepository projects)
{
    public Task<bool> HandleAsync(Guid projectId, Guid userId, CancellationToken token = default) =>
        projects.IsAssignedAsync(projectId, userId, token);
}
