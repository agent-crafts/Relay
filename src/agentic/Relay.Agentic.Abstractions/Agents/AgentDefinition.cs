namespace Relay.Agentic.Abstractions.Agents;

/// <summary>Defines the model configuration and instructions for an agent.</summary>
/// <param name="Name">Nonblank agent name.</param>
/// <param name="Instructions">System instructions describing the agent's behavior.</param>
/// <param name="Model">Model identifier; null uses the configured provider default.</param>
/// <param name="Temperature">Optional sampling temperature; null leaves the provider default.</param>
public sealed record AgentDefinition(string Name, string Instructions, string? Model = null, float? Temperature = null);
