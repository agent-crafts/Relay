using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;
using Relay.Agentic.Abstractions.Tools;
using Relay.Agentic.Abstractions.Tools.Native;
using Relay.Agentic.Abstractions.Tools.Mcp;
using Relay.Agentic.Tools.Mcp;
using Relay.Agentic.Tools.Native;

namespace Relay.Agentic.Tools;

internal static class ToolResolver
{
    public static async Task<IReadOnlyList<AITool>> ResolveAsync(
        IReadOnlyList<ToolDefinition>? definitions, McpClientScope scope,
        CancellationToken cancellationToken, Action? beforeInvocation = null)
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
            if (definition is NativeToolDefinition && !names.Add(definition.Name))
                throw new ArgumentException("Duplicate tool name.", nameof(definitions));

            switch (definition)
            {
                case NativeToolDefinition native:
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
            if (definition is NativeToolDefinition native)
            {
                function = NativeToolFactory.Create(native);
            }
            else
            {
                var mcp = (McpToolDefinition)definition;
                if (!await mcp.Authorize!(cancellationToken))
                    throw new UnauthorizedAccessException("Tool access denied.");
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
            tools.Add(definition.Authorize is null && beforeInvocation is null ? function : new AuthorizedFunction(function, definition.Authorize, beforeInvocation));
        }
        return tools.AsReadOnly();
    }

    private sealed class NamedFunction(AIFunction inner, string name, string description) : DelegatingAIFunction(inner)
    {
        public override string Name => name;
        public override string Description => description;
    }

    private sealed class AuthorizedFunction(AIFunction inner, Func<CancellationToken, Task<bool>>? authorize, Action? beforeInvocation) : DelegatingAIFunction(inner)
    {
        protected override async ValueTask<object?> InvokeCoreAsync(AIFunctionArguments arguments, CancellationToken cancellationToken)
        {
            beforeInvocation?.Invoke();
            if (authorize is not null && !await authorize(cancellationToken)) throw new UnauthorizedAccessException("Tool access denied.");
            return await inner.InvokeAsync(arguments, cancellationToken);
        }
    }
}
