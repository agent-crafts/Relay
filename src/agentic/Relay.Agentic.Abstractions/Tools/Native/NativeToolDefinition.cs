namespace Relay.Agentic.Abstractions.Tools.Native;

public sealed record NativeToolDefinition(string Name, string Description, Delegate Handler)
    : ToolDefinition(Name, Description);
