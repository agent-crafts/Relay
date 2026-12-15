using Relay.Agentic.Abstractions.Tools;

namespace Relay.Agentic.Tools;

/// <summary>Validates common tool definition metadata.</summary>
internal static class ToolValidator
{
    internal const int MaxToolNameLength = 64;

    public static void Validate(ToolDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentException.ThrowIfNullOrWhiteSpace(definition.Name);
        ArgumentException.ThrowIfNullOrWhiteSpace(definition.Description);

        if (definition.Name.Length > MaxToolNameLength ||
            !definition.Name.All(IsValidNameCharacter))
            throw new ArgumentException("Invalid tool name.", nameof(definition));
    }

    private static bool IsValidNameCharacter(char character) =>
        char.IsAsciiLetterOrDigit(character) || character is '_' or '-';
}
