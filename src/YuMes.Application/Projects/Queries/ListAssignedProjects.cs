using Relay.Domain.Entities;
using Relay.Domain.Repositories;

namespace Relay.Application.Projects.Queries;

public sealed class ListAssignedProjectsHandler(IProjectRepository projects)
{
    public Task<IReadOnlyList<ProjectSummary>> HandleAsync(Guid userId, CancellationToken token = default) =>
        projects.ListAssignedAsync(userId, token);
}
