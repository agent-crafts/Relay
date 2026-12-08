namespace Relay.Agentic.Abstractions.Tools;

public interface INativeToolDefinition
{
    NativeToolDefinition GetDefinition();
}

public sealed record NativeToolDefinition(string Name, string Description, Delegate Handler)
    : ToolDefinition(Name, Description)
{
    public Func<CancellationToken, Task<bool>>? Authorize { get; init; }
}
