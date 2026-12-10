using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;
using Relay.Agentic.Abstractions.Tools;
using Relay.Agentic.Abstractions.Tools.Mcp;
using Relay.Agentic.Tools.Execution;
using Relay.Agentic.Tools.Mcp;

namespace Relay.Agentic.Tools.Resolution;

internal static class ToolResolver
{
    private const int MaxToolNameLength = 64;

    public static async Task<IReadOnlyList<AITool>> ResolveAsync(
        IReadOnlyList<AgentToolDefinition>? definitions,
        McpClientScope scope,
        CancellationToken cancellationToken,
        Action? beforeInvocation = null)
    {
        if (definitions is null || definitions.Count == 0)
            return [];

        var names = ValidateDefinitions(definitions);
        var discovered = new Dictionary<string, IList<McpClientTool>>(StringComparer.Ordinal);
        var tools = new List<AITool>(definitions.Count);

        foreach (var definition in definitions)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var function = await ResolveFunctionAsync(
                definition, scope, names, discovered, cancellationToken);

            tools.Add(ApplyInvocationGuard(function, definition, beforeInvocation));
        }

        return tools.AsReadOnly();
    }

    private static HashSet<string> ValidateDefinitions(IReadOnlyList<AgentToolDefinition> definitions)
    {
        // Reserve native names before assigning MCP aliases.
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var definition in definitions)
        {
            ValidateMetadata(definition);

            switch (definition)
            {
                case ToolDefinition native:
                    if (!names.Add(native.Name))
                        throw new ArgumentException("Duplicate tool name.", nameof(definitions));

                    ArgumentNullException.ThrowIfNull(native.Handler);
                    break;

                case McpToolDefinition mcp:
                    ValidateMcpDefinition(mcp);
                    break;

                default:
                    throw new NotSupportedException("Unsupported tool definition type.");
            }
        }

        return names;
    }

    private static void ValidateMetadata(AgentToolDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentException.ThrowIfNullOrWhiteSpace(definition.Name);
        ArgumentException.ThrowIfNullOrWhiteSpace(definition.Description);

        if (definition.Name.Length > MaxToolNameLength ||
            !definition.Name.All(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '-'))
            throw new ArgumentException("Invalid tool name.", "definitions");
    }

    private static void ValidateMcpDefinition(McpToolDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition.Endpoint, "mcp.Endpoint");
        ArgumentException.ThrowIfNullOrWhiteSpace(definition.RemoteName, "mcp.RemoteName");

        if (definition.Authorize is null)
            throw new UnauthorizedAccessException("MCP tool authorization is required.");
    }

    private static async Task<AIFunction> ResolveFunctionAsync(
        AgentToolDefinition definition,
        McpClientScope scope,
        HashSet<string> names,
        Dictionary<string, IList<McpClientTool>> discovered,
        CancellationToken cancellationToken)
    {
        if (definition is ToolDefinition native)
            return ToolFactory.Create(native);

        return await ResolveMcpFunctionAsync(
            (McpToolDefinition)definition, scope, names, discovered, cancellationToken);
    }

    private static async Task<AIFunction> ResolveMcpFunctionAsync(
        McpToolDefinition definition,
        McpClientScope scope,
        HashSet<string> names,
        Dictionary<string, IList<McpClientTool>> discovered,
        CancellationToken cancellationToken)
    {
        // Authorize before connecting to the remote server.
        if (!await definition.Authorize!(cancellationToken))
            throw new UnauthorizedAccessException("Tool access denied.");

        cancellationToken.ThrowIfCancellationRequested();

        var remoteTools = await DiscoverMcpToolsAsync(
            definition.Endpoint, scope, discovered, cancellationToken);

        var remote = remoteTools.SingleOrDefault(t => t.Name == definition.RemoteName)
            ?? throw new InvalidOperationException("Configured MCP tool was not found.");

        var alias = ReserveUniqueName(definition.Name, names);
        return new NamedFunction(remote, alias, definition.Description);
    }

    private static async Task<IList<McpClientTool>> DiscoverMcpToolsAsync(
        Uri endpoint,
        McpClientScope scope,
        Dictionary<string, IList<McpClientTool>> discovered,
        CancellationToken cancellationToken)
    {
        var client = await scope.GetOrCreateAsync(endpoint, cancellationToken);

        if (!discovered.TryGetValue(endpoint.AbsoluteUri, out var remoteTools))
        {
            remoteTools = (await client.ListToolsAsync(cancellationToken: cancellationToken)).ToList();
            discovered.Add(endpoint.AbsoluteUri, remoteTools);
        }

        return remoteTools;
    }

    private static string ReserveUniqueName(string name, HashSet<string> names)
    {
        var alias = name;
        var suffix = 2;

        while (!names.Add(alias))
        {
            var tail = "_" + suffix++;
            alias = name[..Math.Min(name.Length, MaxToolNameLength - tail.Length)] + tail;
        }

        return alias;
    }

    private static AIFunction ApplyInvocationGuard(
        AIFunction function,
        AgentToolDefinition definition,
        Action? beforeInvocation)
    {
        if (definition.Authorize is null && beforeInvocation is null)
            return function;

        return new AuthorizedFunction(function, definition.Authorize, beforeInvocation);
    }

    private sealed class NamedFunction(AIFunction inner, string name, string description)
        : DelegatingAIFunction(inner)
    {
        public override string Name => name;
        public override string Description => description;
    }
}
