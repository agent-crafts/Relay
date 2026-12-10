using Relay.Agentic.Abstractions.Agents;
using Relay.Agentic.Abstractions.Tools;

namespace Relay.Agentic.Abstractions.Runtime;

/// <summary>Describes a single agent execution.</summary>
/// <param name="Agent">Agent configuration and instructions.</param>
/// <param name="Input">Current nonblank user input.</param>
/// <param name="History">Optional previous conversation turns in chronological order.</param>
/// <param name="Tools">Optional capabilities available for this run; null or empty supplies no tools.</param>
public sealed record AgentRunRequest(AgentDefinition Agent, string Input, IReadOnlyList<AgentConversationTurn>? History = null,
    IReadOnlyList<AgentToolDefinition>? Tools = null);
