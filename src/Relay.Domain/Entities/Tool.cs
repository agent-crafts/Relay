using Relay.Domain.Enums;

namespace Relay.Domain.Entities;

public sealed class Tool : Base
{
    public const int NameLimit = 64;
    public const int DisplayNameLimit = 100;
    public const int DescriptionLimit = 2000;

    private Tool(string name, string displayName, string description, ToolType type)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (name.Length > NameLimit || name.Any(c => !char.IsAsciiLetterOrDigit(c) && c != '_' && c != '-'))
            throw new ArgumentException("Invalid tool name.", nameof(name));
        Name = name;
        DisplayName = Agent.ValidateText(displayName, DisplayNameLimit, nameof(displayName));
        Description = Agent.ValidateText(description, DescriptionLimit, nameof(description));
        Type = Enum.IsDefined(type) ? type : throw new ArgumentOutOfRangeException(nameof(type));
    }

    public string Name { get; private set; }
    public string DisplayName { get; private set; }
    public string Description { get; private set; }
    public ToolType Type { get; private set; }
    public ToolStatus Status { get; private set; } = ToolStatus.Disabled;
    public DateTimeOffset? DeletedAtUtc { get; private set; }

    public static Tool Create(string name, string displayName, string description, ToolType type)
        => new(name, displayName, description, type);

    public void Enable() => SetStatus(ToolStatus.Active);
    public void Disable() => SetStatus(ToolStatus.Disabled);

    private void SetStatus(ToolStatus status)
    {
        if (DeletedAtUtc is not null)
            throw new InvalidOperationException("A deleted tool cannot be updated.");
        if (Status == status) return;
        Status = status;
        MarkUpdated();
    }

    public void SoftDelete()
    {
        if (DeletedAtUtc is not null) return;
        MarkUpdated();
        DeletedAtUtc = UpdatedAtUtc;
    }
}
