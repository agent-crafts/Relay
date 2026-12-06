namespace Relay.Agentic.Abstractions.Agents;

public sealed record AgentDefinition(string Name, string Instructions, string? Model = null, float? Temperature = null);
