namespace Relay.Agentic.Abstractions.Runtime;

/// <summary>Contains the output of a completed agent run.</summary>
/// <param name="Output">Text returned by the agent.</param>
public sealed record AgentRunResult(string Output);
