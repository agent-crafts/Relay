using Relay.Agentic.Abstractions.Core;

namespace Relay.Agentic.Abstractions.Middleware;

/// <summary>Provides tool invocation metadata and a callback to abort the enclosing agent run.</summary>
/// <param name="Request">Request for the enclosing agent run.</param>
/// <param name="ToolName">Model-facing name of the invoked tool.</param>
/// <param name="Arguments">Read-only dictionary of untrusted tool arguments; values are not necessarily immutable.</param>
/// <param name="AbortRun">Requests cancellation of the enclosing agent run with a nonblank reason. Use only during the invocation.</param>
public sealed record ToolInvocationContext(
    AgentRunRequest Request,
    string ToolName,
    IReadOnlyDictionary<string, object?> Arguments,
    Action<string> AbortRun);
