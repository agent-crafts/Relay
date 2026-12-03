namespace Relay.Domain.Entities;

public sealed class Department : Base
{
    public const int NameLimit = 100;

    private Department(string name) => Name = Agent.ValidateText(name, NameLimit, nameof(name));

    public string Name { get; private set; }

    public static Department Create(string name) => new(name);

    public void Rename(string name)
    {
        Name = Agent.ValidateText(name, NameLimit, nameof(name));
        MarkUpdated();
    }
}
