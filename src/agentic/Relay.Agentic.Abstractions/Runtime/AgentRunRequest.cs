using Relay.Agentic.Abstractions.Agents;
using Relay.Agentic.Abstractions.Tools;

namespace Relay.Agentic.Abstractions.Runtime;

public sealed record AgentRunRequest(AgentDefinition Agent, string Input, IReadOnlyList<AgentConversationTurn>? History = null,
    IReadOnlyList<NativeToolDefinition>? NativeTools = null);
