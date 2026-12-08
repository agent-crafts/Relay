using Relay.Domain.Entities;
using Relay.Domain.Repositories;

namespace Relay.Application.Projects.Queries;

public sealed class CheckProjectAssignmentHandler(IProjectRepository projects)
{
    public Task<bool> HandleAsync(Guid projectId, Guid userId, CancellationToken token = default) =>
        projects.IsAssignedAsync(projectId, userId, token);
}
