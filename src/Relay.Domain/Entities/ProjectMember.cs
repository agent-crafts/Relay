namespace Relay.Domain.Entities;

public sealed class ProjectMember : Base
{
    private ProjectMember(Guid projectId, Guid userId)
    {
        ProjectId = projectId != Guid.Empty ? projectId : throw new ArgumentException("A project identifier is required.", nameof(projectId));
        UserId = userId != Guid.Empty ? userId : throw new ArgumentException("A user identifier is required.", nameof(userId));
    }

    public Guid ProjectId { get; private set; }
    public Guid UserId { get; private set; }

    public static ProjectMember Create(Guid projectId, Guid userId)
        => new(projectId, userId);
}
