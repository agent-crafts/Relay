namespace Relay.Agentic.Abstractions.Tools;

/// <summary>Common metadata for a capability supplied to an agent run.</summary>
/// <param name="Name">Model-facing tool identifier, up to 64 ASCII letters, digits, underscores or hyphens.</param>
/// <param name="Description">Nonblank description used by the model to select the tool.</param>
public abstract record AgentToolDefinition(string Name, string Description)
{
    /// <summary>Optional application authorization callback. Return false to deny execution.</summary>
    /// <remarks>Required for MCP tools. The runtime checks MCP authorization before discovery and checks configured authorization again before invoking the tool.</remarks>
    public Func<CancellationToken, Task<bool>>? Authorize { get; init; }
}
