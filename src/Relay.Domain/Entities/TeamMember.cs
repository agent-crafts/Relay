using Relay.Domain.Enums;

namespace Relay.Domain.Entities;

public sealed class TeamMember : Base
{
    public const int NameLimit = 100;
    public const int IconLimit = 100;
    public const int JobTitleLimit = 100;
    public const int DescriptionLimit = 2000;
    public const int AdditionalInstructionsLimit = 20000;

    private TeamMember(string name, string icon, string jobTitle, Guid agentId, Guid departmentId, string? description, string? additionalInstructions)
    {
        Name = Agent.ValidateText(name, NameLimit, nameof(name));
        Icon = TeamMemberAvatars.IsValid(icon) ? icon : throw new ArgumentException("Select a valid avatar.", nameof(icon));
        JobTitle = Agent.ValidateText(jobTitle, JobTitleLimit, nameof(jobTitle));
        AgentId = RequiredId(agentId, nameof(agentId));
        DepartmentId = RequiredId(departmentId, nameof(departmentId));
        Description = OptionalText(description, DescriptionLimit, nameof(description));
        AdditionalInstructions = OptionalText(additionalInstructions, AdditionalInstructionsLimit, nameof(additionalInstructions));
    }

    public string Name { get; private set; }
    public string Icon { get; private set; }
    public string JobTitle { get; private set; }
    public string? Description { get; private set; }
    public string? AdditionalInstructions { get; private set; }
    public Guid? ProjectId { get; private set; }
    public void AssignProject(Guid projectId)
    {
        if (ProjectId.HasValue) throw new InvalidOperationException("Project cannot be changed.");
        ProjectId = RequiredId(projectId, nameof(projectId));
    }

    public Guid AgentId { get; private set; }
    public Guid DepartmentId { get; private set; }
    public Guid? ReportsToId { get; private set; }
    public TeamMemberStatus Status { get; private set; } = TeamMemberStatus.Offline;
    public bool IsActive { get; private set; } = true;

    public static TeamMember Create(string name, string icon, string jobTitle, Guid agentId, Guid departmentId, string? description = null, string? additionalInstructions = null)
        => new(name, icon, jobTitle, agentId, departmentId, description, additionalInstructions);

    public void Update(string name, string icon, string jobTitle, Guid agentId, Guid departmentId, string? description, string? additionalInstructions)
    {
        if (!IsActive) throw new InvalidOperationException("An inactive team member cannot be updated.");
        var validated = Create(name, icon, jobTitle, agentId, departmentId, description, additionalInstructions);
        Name = validated.Name;
        Icon = validated.Icon;
        JobTitle = validated.JobTitle;
        AgentId = validated.AgentId;
        DepartmentId = validated.DepartmentId;
        Description = validated.Description;
        AdditionalInstructions = validated.AdditionalInstructions;
        MarkUpdated();
    }

    public void SetReportingLine(Guid? reportsToId, IReadOnlyDictionary<Guid, Guid?> reportingLines)
    {
        if (!IsActive) throw new InvalidOperationException("An inactive team member cannot change reporting lines.");
        var visited = new HashSet<Guid> { Id };
        var current = reportsToId;
        while (current is Guid id)
        {
            if (!visited.Add(id)) throw new InvalidOperationException("Reporting lines cannot contain cycles.");
            if (!reportingLines.TryGetValue(id, out current)) throw new ArgumentException("Reporting member does not exist.", nameof(reportsToId));
        }
        ReportsToId = reportsToId;
        MarkUpdated();
    }

    public void SetStatus(TeamMemberStatus status)
    {
        if (!Enum.IsDefined(status)) throw new ArgumentOutOfRangeException(nameof(status));
        if (!IsActive) throw new InvalidOperationException("An inactive team member cannot change operational status.");
        Status = status;
        MarkUpdated();
    }

    public void SoftDelete()
    {
        if (!IsActive) return;
        IsActive = false;
        Status = TeamMemberStatus.Offline;
        MarkUpdated();
    }

    private static Guid RequiredId(Guid id, string parameter) => id != Guid.Empty ? id : throw new ArgumentException("An identifier is required.", parameter);
    private static string? OptionalText(string? value, int limit, string parameter) => string.IsNullOrWhiteSpace(value) ? null : Agent.ValidateText(value, limit, parameter);
}
