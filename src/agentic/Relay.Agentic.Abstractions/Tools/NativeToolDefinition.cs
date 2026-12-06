namespace Relay.Agentic.Abstractions.Tools;

/// <summary>Describes a trusted, in-process capability supplied by the application for a run.</summary>
public sealed record NativeToolDefinition(string Name, string Description, Delegate Handler)
    : ToolDefinition(Name, Description);
