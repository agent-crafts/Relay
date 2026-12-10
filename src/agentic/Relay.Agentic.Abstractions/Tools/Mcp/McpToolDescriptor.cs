namespace Relay.Agentic.Abstractions.Tools.Mcp;

/// <summary>Metadata discovered from a remote server, independent of a live client.</summary>
/// <param name="Name">Exact remote tool name.</param>
/// <param name="Description">Optional description advertised by the server.</param>
/// <param name="InputSchema">JSON input schema advertised by the server.</param>
public sealed record McpToolDescriptor(string Name, string? Description, string InputSchema);
