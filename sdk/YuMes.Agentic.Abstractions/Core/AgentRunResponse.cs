namespace YuMes.Agentic.Abstractions.Core;

/// <summary>Contains the output of a completed agent run.</summary>
/// <param name="Output">Text returned by the agent.</param>
public sealed record AgentRunResponse(string Output);

/// <summary>Contains the structured output of a completed agent run.</summary>
/// <typeparam name="T">The requested output type.</typeparam>
/// <param name="Output">The deserialized structured output.</param>
public sealed record AgentRunResponse<T>(T Output);
