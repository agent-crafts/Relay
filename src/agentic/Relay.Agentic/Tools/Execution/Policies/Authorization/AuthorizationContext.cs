namespace Relay.Agentic.Tools.Execution.Policies.Authorization;

/// <summary>Additional authorization for a configured tool, before discovery or invocation.</summary>
public sealed record AuthorizationContext(string ToolName, bool IsDiscovery);
