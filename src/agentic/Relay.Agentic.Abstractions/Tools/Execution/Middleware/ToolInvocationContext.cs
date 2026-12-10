namespace Relay.Agentic.Abstractions.Tools;

/// <summary>Tool invocation metadata. Arguments are untrusted model input.</summary>
public sealed record ToolInvocationContext(
    string AgentName,
    string ToolName,
    IReadOnlyDictionary<string, object?> Arguments,
    Action<string> AbortRun);
