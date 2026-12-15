namespace YuMes.Agentic.Abstractions.Mcp;

/// <summary>Represents metadata advertised by a remote MCP server.</summary>
/// <param name="Name">Exact remote tool name.</param>
/// <param name="Description">Optional description of the tool's purpose.</param>
/// <param name="InputSchema">JSON schema describing the tool's input arguments.</param>
public sealed record McpToolMetadata(
    string Name,
    string? Description,
    string InputSchema);
