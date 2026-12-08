using Relay.Domain.Entities;
using Relay.Domain.Repositories;

namespace Relay.Application.Projects.Queries;

public sealed class ListProjectMembersHandler(IProjectRepository projects)
{
    public Task<IReadOnlyList<ProjectMemberSummary>> HandleAsync(Guid projectId, CancellationToken token = default) =>
        projects.ListMembersAsync(projectId, token);
}
