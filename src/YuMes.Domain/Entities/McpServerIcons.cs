namespace YuMes.Domain.Entities;

public static class McpServerIcons
{
    public const string Default = "tool-mcp";
    public const int MaxLength = 32;

    public static IReadOnlyList<string> All { get; } = Array.AsReadOnly(new[]
    {
        Default, "server-cog", "tool-http", "tools", "code-xml", "shield-check"
    });

    public static bool IsValid(string? icon) => icon is not null && All.Contains(icon, StringComparer.Ordinal);
    public static string ForDisplay(string? icon) => IsValid(icon) ? icon! : Default;
}
