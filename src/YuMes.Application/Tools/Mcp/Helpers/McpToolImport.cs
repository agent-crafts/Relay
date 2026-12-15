using System.Globalization;
using YuMes.Agentic.Abstractions.Mcp;
using YuMes.Domain.Entities;
using YuMes.Domain.Enums;

namespace YuMes.Application.Tools.Mcp.Helpers;

internal static class McpToolImport
{
    public static bool IsValidSelection(string[] selected) =>
        selected.Length is > 0 and <= 100 &&
        selected.Distinct(StringComparer.Ordinal).Count() == selected.Length;

    public static bool IsValidName(string name) =>
        !string.IsNullOrWhiteSpace(name) &&
        name.Length <= Tool.NameLimit &&
        name.All(character => char.IsAsciiLetterOrDigit(character) || character is '_' or '-');

    public static (Tool Tool, McpTool Remote) CreateEntry(McpServer server, McpToolMetadata descriptor)
    {
        var name = descriptor.Name;
        var displayName = CultureInfo.InvariantCulture.TextInfo.ToTitleCase(name.Replace('_', ' '));
        var description = string.IsNullOrWhiteSpace(descriptor.Description) ? name : descriptor.Description;
        var tool = Tool.Create(name, displayName, description, ToolType.Mcp, descriptor.InputSchema);

        return (tool, McpTool.Create(tool, server, name));
    }
}
