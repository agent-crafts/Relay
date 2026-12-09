namespace Relay.Agentic.Abstractions.Tools;

public sealed record DelegateToolDefinition(string Name, string Description, Delegate Handler)
    : ToolDefinition(Name, Description);
