namespace Relay.Agentic.Abstractions.Runtime;

/// <summary>Represents a completed user and assistant conversation turn.</summary>
/// <param name="User">Previous user message.</param>
/// <param name="Assistant">Previous assistant response.</param>
public sealed record AgentConversationTurn(string User, string Assistant);
