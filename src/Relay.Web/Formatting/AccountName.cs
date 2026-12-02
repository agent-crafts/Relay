using System.Globalization;

namespace Relay.Web.Formatting;

public static class AccountName
{
    public static string ForDisplay(string? name)
    {
        if (string.IsNullOrWhiteSpace(name)) return "Workspace account";
        var first = StringInfo.GetNextTextElement(name);
        return first.ToUpperInvariant() + name[first.Length..];
    }
}