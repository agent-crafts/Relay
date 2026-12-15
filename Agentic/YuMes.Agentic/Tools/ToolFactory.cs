using Microsoft.Extensions.AI;
using Relay.Agentic.Abstractions.Tools;

namespace Relay.Agentic.Tools;

/// <summary>Coordinates tool validation and creation using registered factories.</summary>
internal sealed class ToolFactory(IEnumerable<IToolFactory> factories)
{
    public async Task<IReadOnlyList<AITool>> CreateAsync(
        IReadOnlyList<ToolDefinition>? definitions,
        CancellationToken cancellationToken)
    {
        if (definitions is null || definitions.Count == 0)
            return [];

        var available = factories.ToArray();
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var plans = new List<(ToolDefinition Definition, IToolFactory Factory)>();

        // Complete preflight before any factory performs remote discovery.
        foreach (var definition in definitions)
        {
            ValidateDefinition(definition);
            var factory = available.SingleOrDefault(f => f.CanCreate(definition))
                ?? throw new NotSupportedException("Unsupported tool definition type.");
            factory.Validate(definition, names);
            plans.Add((definition, factory));
        }

        var tools = new List<AITool>(plans.Count);
        foreach (var (definition, factory) in plans)
        {
            cancellationToken.ThrowIfCancellationRequested();
            tools.Add(await factory.CreateAsync(definition, names, cancellationToken));
        }

        return tools.AsReadOnly();
    }

    internal const int MaxToolNameLength = 64;

    private static void ValidateDefinition(ToolDefinition definition)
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
