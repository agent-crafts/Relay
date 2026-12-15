using Relay.Agentic.Abstractions.Mcp;
using Relay.Agentic.Abstractions.Tools;

namespace Relay.Agentic.Tools;

/// <summary>Validates tool definitions and reserves local function names before resolution.</summary>
internal static class ToolValidator
{
    internal const int MaxToolNameLength = 64;

    public static HashSet<string> Validate(IReadOnlyList<ToolDefinition> definitions)
    {
        // Reserve function tool names before assigning MCP aliases.
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var definition in definitions)
        {
            ValidateMetadata(definition);

            switch (definition)
            {
                case FunctionDefinition functionTool:
                    if (!names.Add(functionTool.Name))
                        throw new ArgumentException("Duplicate tool name.", nameof(definitions));

                    ArgumentNullException.ThrowIfNull(functionTool.Handler);
                    break;

                case McpToolDefinition mcp:
                    ValidateMcpDefinition(mcp);
                    break;

                default:
                    throw new NotSupportedException("Unsupported tool definition type.");
            }
        }

        return names;
    }

    private static void ValidateMetadata(ToolDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentException.ThrowIfNullOrWhiteSpace(definition.Name);
        ArgumentException.ThrowIfNullOrWhiteSpace(definition.Description);

        if (definition.Name.Length > MaxToolNameLength ||
            !definition.Name.All(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '-'))
            throw new ArgumentException("Invalid tool name.", "definitions");
    }

    private static void ValidateMcpDefinition(McpToolDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition.Connection, "mcp.Connection");
        ArgumentException.ThrowIfNullOrWhiteSpace(definition.RemoteName, "mcp.RemoteName");

        if (definition.Authorize is null)
            throw new UnauthorizedAccessException("MCP tool authorization is required.");
    }
}
