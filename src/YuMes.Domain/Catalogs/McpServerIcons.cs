namespace YuMes.Domain.Catalogs;

public sealed record McpServerIconOption(string Id, string Label);

public static class McpServerIcons
{
    public const string Default = "tool-mcp";
    public const int MaxLength = 32;

    public static IReadOnlyList<McpServerIconOption> Options { get; } = Array.AsReadOnly(new McpServerIconOption[]
    {
        new(Default, "Connector"),
        new("server-cog", "Server"),
        new("tool-http", "Globe"),
        new("tools", "Tools"),
        new("code-xml", "Code"),
        new("shield-check", "Security")
    });

    public static IReadOnlyList<string> All { get; } = Array.AsReadOnly(Options.Select(option => option.Id).ToArray());

    public static bool IsValid(string? icon) => icon is not null && All.Contains(icon, StringComparer.Ordinal);
    public static string ForDisplay(string? icon) => IsValid(icon) ? icon! : Default;
}
