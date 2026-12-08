using Relay.Domain.Entities;
using Relay.Domain.Repositories;

namespace Relay.Application.Projects.Queries;

public sealed class GetProjectHandler(IProjectRepository projects)
{
    public Task<Project?> HandleAsync(Guid id, CancellationToken token = default) =>
        projects.GetByIdAsync(id, token);
}
