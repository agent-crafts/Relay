using Microsoft.Extensions.AI;
using Relay.Agentic.Abstractions.Mcp;
using Relay.Agentic.Abstractions.Tools;
using Relay.Agentic.Mcp;
using Relay.Agentic.Tools.Mcp;

namespace Relay.Agentic.Tools;

/// <summary>Creates executable agent tools from definitions, applying validation and authorization.</summary>
internal static class ToolFactory
{
    public static async Task<IReadOnlyList<AITool>> CreateAsync(
        IReadOnlyList<ToolDefinition>? definitions,
        McpClientScope scope,
        CancellationToken cancellationToken)
    {
        if (definitions is null || definitions.Count == 0)
            return [];

        var names = ValidateDefinitions(definitions);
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

    private static HashSet<string> ValidateDefinitions(IReadOnlyList<ToolDefinition> definitions)
    {
        // Reserve function tool names before assigning MCP aliases.
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var definition in definitions)
        {
            ToolValidator.Validate(definition);

            switch (definition)
            {
                case FunctionDefinition functionTool:
                    if (!names.Add(functionTool.Name))
                        throw new ArgumentException("Duplicate tool name.", nameof(definitions));

                    FunctionFactory.Validate(functionTool);
                    break;

                case McpToolDefinition mcp:
                    McpToolResolver.Validate(mcp);
                    break;

                default:
                    throw new NotSupportedException("Unsupported tool definition type.");
            }
        }

        return names;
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
