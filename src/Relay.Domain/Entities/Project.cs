namespace Relay.Domain.Entities;

public sealed class Project : Base
{
    public const int NameLimit = 100;

    private Project(string name) => Name = Agent.ValidateText(name, NameLimit, nameof(name));

    public string Name { get; private set; }
    public bool IsActive { get; private set; } = true;

    public static Project Create(string name) => new(name);

    public void Rename(string name)
    {
        if (!IsActive) throw new InvalidOperationException("An inactive project cannot be renamed.");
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
