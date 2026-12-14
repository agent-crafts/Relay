using System.Text.Json;

namespace Relay.Application.Tools.Mcp;

/// <summary>Conservative policy for the GitHub issue and file read contracts.</summary>
public static class GitHubReadPolicy
{
    public static bool Allows(string remoteName, string? repository,
        IReadOnlyDictionary<string, object?> arguments)
    {
        if (string.IsNullOrWhiteSpace(repository))
            return false;

        if (!TryString(arguments, "owner", out var owner) ||
            !TryString(arguments, "repo", out var repo) ||
            !string.Equals($"{owner}/{repo}", repository, StringComparison.OrdinalIgnoreCase))
            return false;

        return remoteName switch
        {
            "issue_read" => TryString(arguments, "method", out var method) &&
                method == "get" && arguments.Keys.All(k => k is "owner" or "repo" or "method" or "issue_number"),
            "get_file_contents" => arguments.Keys.All(k => k is "owner" or "repo" or "path" or "ref" or "sha"),
            _ => false
        };
    }

    private static bool TryString(IReadOnlyDictionary<string, object?> args, string key, out string value)
    {
        args.TryGetValue(key, out var raw);
        value = raw switch
        {
            string s => s,
            JsonElement { ValueKind: JsonValueKind.String } j => j.GetString() ?? "",
            _ => ""
        };
        return !string.IsNullOrWhiteSpace(value);
    }
}
