namespace Relay.Domain.Entities;

public sealed class Department : Base
{
    public const int NameLimit = 100;

    private Department(string name) => Name = Agent.ValidateText(name, NameLimit, nameof(name));

    public string Name { get; private set; }
    public bool IsActive { get; private set; } = true;

    public static Department Create(string name) => new(name);

    public void Rename(string name)
    {
        if (!IsActive) throw new InvalidOperationException("An inactive department cannot be renamed.");
        Name = Agent.ValidateText(name, NameLimit, nameof(name));
        MarkUpdated();
    }

    public void SoftDelete()
    {
        if (!IsActive) return;
        IsActive = false;
        MarkUpdated();
    }
}
