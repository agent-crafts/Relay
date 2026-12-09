using System.Text.Json;
using Relay.Domain.Enums;

namespace Relay.Domain.Entities;

public sealed class McpTool : Base
{
    public const int RemoteNameLimit = 256;

    private McpTool(Guid toolId, Guid mcpServerId, string remoteName, string inputSchema)
    {
        if (toolId == Guid.Empty) throw new ArgumentException("Invalid tool ID.", nameof(toolId));
        if (mcpServerId == Guid.Empty) throw new ArgumentException("Invalid server ID.", nameof(mcpServerId));
        ArgumentException.ThrowIfNullOrWhiteSpace(remoteName);
        if (remoteName.Length > RemoteNameLimit || remoteName.Any(char.IsControl))
            throw new ArgumentException("Invalid remote tool name.", nameof(remoteName));
        ArgumentException.ThrowIfNullOrWhiteSpace(inputSchema);
        using var document = JsonDocument.Parse(inputSchema);
        if (document.RootElement.ValueKind != JsonValueKind.Object ||
            !document.RootElement.TryGetProperty("type", out var type) ||
            type.ValueKind != JsonValueKind.String || type.GetString() != "object")
            throw new ArgumentException("An object input schema is required.", nameof(inputSchema));
        ToolId = toolId;
        McpServerId = mcpServerId;
        RemoteName = remoteName;
        InputSchema = inputSchema;
    }

    public Guid ToolId { get; private set; }
    public Guid McpServerId { get; private set; }
    public string RemoteName { get; private set; }
    public string InputSchema { get; private set; }

    public static McpTool Create(Tool tool, McpServer server, string remoteName, string inputSchema)
    {
        ArgumentNullException.ThrowIfNull(tool);
        ArgumentNullException.ThrowIfNull(server);
        if (tool.Type != ToolType.Mcp || tool.DeletedAtUtc is not null)
            throw new ArgumentException("A non-deleted MCP tool is required.", nameof(tool));
        return new(tool.Id, server.Id, remoteName, inputSchema);
    }
}
