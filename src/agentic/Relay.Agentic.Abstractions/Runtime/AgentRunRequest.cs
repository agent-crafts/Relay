using Relay.Agentic.Abstractions.Agents;

namespace Relay.Agentic.Abstractions.Runtime;

public sealed record AgentRunRequest(AgentDefinition Agent, string Input, IReadOnlyList<AgentConversationTurn>? History = null);
