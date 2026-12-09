using Microsoft.Extensions.AI;
using Relay.Agentic.Abstractions.Tools;
using Relay.Agentic.Abstractions.Tools.Native;

namespace Relay.Agentic.Tools;

internal static class ToolResolver
{
    public static IReadOnlyList<AITool> Resolve(IReadOnlyList<ToolDefinition>? definitions)
    {
        if (definitions is null || definitions.Count == 0)
            return [];

        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var tools = new List<AITool>(definitions.Count);

        foreach (var definition in definitions)
        {
            ArgumentNullException.ThrowIfNull(definition);
            ArgumentException.ThrowIfNullOrWhiteSpace(definition.Name);
            ArgumentException.ThrowIfNullOrWhiteSpace(definition.Description);

            if (definition.Name.Length > 64 || !definition.Name.All(c =>
                char.IsAsciiLetterOrDigit(c) || c is '_' or '-'))
                throw new ArgumentException("Invalid tool name.", nameof(definitions));

            if (!names.Add(definition.Name))
                throw new ArgumentException("Duplicate tool name.", nameof(definitions));

            tools.Add(definition switch
            {
                NativeToolDefinition native => ResolveNative(native),
                _ => throw new NotSupportedException("Unsupported tool definition type.")
            });
        }

        return tools.AsReadOnly();
    }

    private static AIFunction ResolveNative(NativeToolDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition.Handler);

        var function = AIFunctionFactory.Create(definition.Handler,
            name: definition.Name, description: definition.Description);
        return definition.Authorize is null ? function : new AuthorizedFunction(function, definition.Authorize);
    }

    private sealed class AuthorizedFunction(AIFunction inner, Func<CancellationToken, Task<bool>> authorize) : DelegatingAIFunction(inner)
    {
        protected override async ValueTask<object?> InvokeCoreAsync(AIFunctionArguments arguments, CancellationToken cancellationToken)
        {
            if (!await authorize(cancellationToken)) throw new UnauthorizedAccessException("Tool access denied.");
            return await inner.InvokeAsync(arguments, cancellationToken);
        }
    }
}
