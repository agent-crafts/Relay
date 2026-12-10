using Relay.Agentic.Tools.Execution.Policies.Authorization;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;
using Relay.Agentic.Abstractions.Tools;
using Relay.Agentic.Abstractions.Tools.Mcp;
using Relay.Agentic.Tools.Mcp;
using Relay.Agentic.Tools.Execution;

namespace Relay.Agentic.Tools;

internal static class ToolResolver
{
    public static async Task<IReadOnlyList<AITool>> ResolveAsync(
        IReadOnlyList<AgentToolDefinition>? definitions, McpClientScope scope,
        CancellationToken cancellationToken, Action? beforeInvocation = null, IToolPolicy<AuthorizationContext, bool>? policy = null)
    {
        if (definitions is null || definitions.Count == 0)
            return [];

        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var definition in definitions)
        {
            ArgumentNullException.ThrowIfNull(definition);
            ArgumentException.ThrowIfNullOrWhiteSpace(definition.Name);
            ArgumentException.ThrowIfNullOrWhiteSpace(definition.Description);
            if (definition.Name.Length > 64 || !definition.Name.All(c =>
                char.IsAsciiLetterOrDigit(c) || c is '_' or '-'))
                throw new ArgumentException("Invalid tool name.", nameof(definitions));
            if (definition is ToolDefinition && !names.Add(definition.Name))
                throw new ArgumentException("Duplicate tool name.", nameof(definitions));

            switch (definition)
            {
                case ToolDefinition native:
                    ArgumentNullException.ThrowIfNull(native.Handler);
                    break;
                case McpToolDefinition mcp:
                    ArgumentNullException.ThrowIfNull(mcp.Endpoint);
                    ArgumentException.ThrowIfNullOrWhiteSpace(mcp.RemoteName);
                    if (mcp.Authorize is null)
                        throw new UnauthorizedAccessException("MCP tool authorization is required.");
                    break;
                default:
                    throw new NotSupportedException("Unsupported tool definition type.");
            }
        }

        var tools = new List<AITool>(definitions.Count);
        var discovered = new Dictionary<string, IList<McpClientTool>>(StringComparer.Ordinal);
        foreach (var definition in definitions)
        {
            cancellationToken.ThrowIfCancellationRequested();
            AIFunction function;
            if (definition is ToolDefinition native)
            {
                function = ToolFactory.Create(native);
            }
            else
            {
                var mcp = (McpToolDefinition)definition;
                if (!await mcp.Authorize!(cancellationToken) ||
                    (policy is not null && !await policy.EvaluateAsync(new AuthorizationContext(mcp.Name, true), cancellationToken)))
                    throw new UnauthorizedAccessException("Tool access denied.");
                cancellationToken.ThrowIfCancellationRequested();
                var client = await scope.GetOrCreateAsync(mcp.Endpoint, cancellationToken);
                if (!discovered.TryGetValue(mcp.Endpoint.AbsoluteUri, out var remoteTools))
                {
                    remoteTools = (await client.ListToolsAsync(cancellationToken: cancellationToken)).ToList();
                    discovered.Add(mcp.Endpoint.AbsoluteUri, remoteTools);
                }
                var remote = remoteTools.SingleOrDefault(t => t.Name == mcp.RemoteName)
                    ?? throw new InvalidOperationException("Configured MCP tool was not found.");
                var alias = mcp.Name;
                if (!names.Add(alias))
                {
                    var suffix = 2;
                    do
                    {
                        var tail = "_" + suffix++;
                        alias = mcp.Name[..Math.Min(mcp.Name.Length, 64 - tail.Length)] + tail;
                    } while (!names.Add(alias));
                }
                function = new NamedFunction(remote, alias, mcp.Description);
            }
            tools.Add(definition.Authorize is null && beforeInvocation is null && policy is null ? function : new AuthorizedFunction(function, definition.Authorize, beforeInvocation, policy, definition.Name));
        }
        return tools.AsReadOnly();
    }

    private sealed class NamedFunction(AIFunction inner, string name, string description) : DelegatingAIFunction(inner)
    {
        public override string Name => name;
        public override string Description => description;
    }
}
