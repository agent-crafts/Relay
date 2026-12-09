namespace Relay.Agentic.Abstractions.Tools;

public sealed record ToolDefinition(string Name, string Description, Delegate Handler)
    : AgentToolDefinition(Name, Description);
