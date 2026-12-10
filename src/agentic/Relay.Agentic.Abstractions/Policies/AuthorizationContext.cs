namespace Relay.Agentic.Abstractions.Policies;

/// <summary>Additional authorization for a configured tool, before discovery or invocation.</summary>
public sealed record AuthorizationContext(string ToolName, bool IsDiscovery);
