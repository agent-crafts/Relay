using Microsoft.Extensions.AI;
using Relay.Agentic.Abstractions.Mcp;
using Relay.Agentic.Abstractions.Tools;
using Relay.Agentic.Mcp;
using Relay.Agentic.Tools.Mcp;

namespace Relay.Agentic.Tools;

/// <summary>Coordinates validation, resolution and authorization of agent tools.</summary>
internal static class ToolResolver
{
    public static async Task<IReadOnlyList<AITool>> ResolveAsync(
        IReadOnlyList<ToolDefinition>? definitions,
        McpClientScope scope,
        CancellationToken cancellationToken)
    {
        if (definitions is null || definitions.Count == 0)
            return [];

        var names = ToolValidator.Validate(definitions);
        var mcpResolver = new McpToolResolver(scope);
        var tools = new List<AITool>(definitions.Count);

        foreach (var definition in definitions)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var function = definition switch
            {
                FunctionDefinition local => FunctionFactory.Create(local),
                McpToolDefinition remote => await mcpResolver.ResolveAsync(
                    remote, names, cancellationToken),
                _ => throw new NotSupportedException("Unsupported tool definition type.")
            };

            tools.Add(ApplyAuthorization(function, definition));
        }

        return tools.AsReadOnly();
    }

    private static AIFunction ApplyAuthorization(
        AIFunction function,
        ToolDefinition definition)
    {
        if (definition.Authorize is not { } authorize)
            return function;

        return new FunctionAccessGuard(function, authorize, (definition as McpToolDefinition)?.AuthorizeArguments);
    }
}
