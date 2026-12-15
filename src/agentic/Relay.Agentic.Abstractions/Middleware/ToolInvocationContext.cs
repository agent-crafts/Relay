namespace Relay.Agentic.Abstractions.Tools;

/// <summary>Provides invocation metadata and cooperative run cancellation to middleware.</summary>
/// <param name="AgentName">Name of the executing agent.</param>
/// <param name="ToolName">Model-facing name of the invoked tool.</param>
/// <param name="Arguments">Read-only argument dictionary containing untrusted model input; values are not necessarily immutable.</param>
/// <param name="AbortRun">Callback accepting a nonblank reason to request cancellation of the entire run. Use only during the invocation.</param>
public sealed record ToolInvocationContext(
    string AgentName,
    string ToolName,
    IReadOnlyDictionary<string, object?> Arguments,
    Action<string> AbortRun);
