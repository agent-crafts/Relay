namespace Relay.Agentic.Abstractions.Tools.Mcp.Authentication;

public static class McpApiKeyHeaderPolicy
{
    public static bool IsAllowed(string? name) =>
        !string.IsNullOrEmpty(name) && name.Length <= 128 &&
        (name.Equals("Api-Key", StringComparison.OrdinalIgnoreCase) ||
         (name.StartsWith("X-", StringComparison.OrdinalIgnoreCase) &&
          (name.EndsWith("-Key", StringComparison.OrdinalIgnoreCase) ||
           name.EndsWith("-Token", StringComparison.OrdinalIgnoreCase)))) &&
        name.All(c => char.IsAsciiLetterOrDigit(c) || c == '-') &&
        !name.StartsWith("X-Forwarded-", StringComparison.OrdinalIgnoreCase) &&
        !name.StartsWith("X-Original-", StringComparison.OrdinalIgnoreCase) &&
        !name.StartsWith("X-Rewrite-", StringComparison.OrdinalIgnoreCase);
}
