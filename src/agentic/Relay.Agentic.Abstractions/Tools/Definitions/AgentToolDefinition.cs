namespace Relay.Agentic.Abstractions.Tools;

/// <summary>Common metadata for a capability supplied to an agent run.</summary>
public abstract record AgentToolDefinition(string Name, string Description)
{
    public Func<CancellationToken, Task<bool>>? Authorize { get; init; }
}
