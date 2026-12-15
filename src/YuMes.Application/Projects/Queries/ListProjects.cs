using Relay.Domain.Entities;
using Relay.Domain.Repositories;

namespace Relay.Application.Projects.Queries;

public sealed class ListProjectsHandler(IProjectRepository projects)
{
    public Task<IReadOnlyList<ProjectSummary>> HandleAsync(CancellationToken token = default) =>
        projects.ListAsync(token);
}
