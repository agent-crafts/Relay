namespace Relay.Agentic.Abstractions.Tools.Mcp;

/// <summary>Metadata discovered from a remote server, independent of a live client.</summary>
public sealed record McpToolDescriptor(string Name, string? Description, string InputSchema);
