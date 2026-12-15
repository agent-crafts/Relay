using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;
using Relay.Agentic.Abstractions.Mcp;
using Relay.Agentic.Abstractions.Tools;
using Relay.Agentic.Tools;
using Relay.Agentic.Tools.Mcp;

namespace Relay.Agentic.Mcp;

/// <summary>Resolves remote functions and caches discovery results for one resolution operation.</summary>
internal sealed class McpToolFactory(McpClientScope scope) : IToolFactory
{
    private readonly Dictionary<(string Endpoint, string? CredentialReference), IList<McpClientTool>> _discovered = new();

    public bool CanCreate(ToolDefinition definition) => definition is McpToolDefinition;

    void IToolFactory.Validate(ToolDefinition definition, HashSet<string> names) =>
        Validate((McpToolDefinition)definition);

    public async Task<AIFunction> CreateAsync(
        ToolDefinition definition,
        HashSet<string> names,
        CancellationToken cancellationToken)
    {
        var mcp = (McpToolDefinition)definition;
        var function = await ResolveAsync(mcp, names, cancellationToken);
        return new FunctionAccessGuard(function, mcp.Authorize!, mcp.AuthorizeArguments);
    }

    public static void Validate(McpToolDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition.Connection, "mcp.Connection");
        ArgumentException.ThrowIfNullOrWhiteSpace(definition.RemoteName, "mcp.RemoteName");

        if (definition.Authorize is null)
            throw new UnauthorizedAccessException("MCP tool authorization is required.");
    }

    public async Task<AIFunction> ResolveAsync(
        McpToolDefinition definition,
        HashSet<string> names,
        CancellationToken cancellationToken)
    {
        Validate(definition);

        // Authorize before connecting to the remote server.
        if (!await definition.Authorize!(cancellationToken))
            throw new UnauthorizedAccessException("Tool access denied.");

        cancellationToken.ThrowIfCancellationRequested();

        var remoteTools = await DiscoverMcpToolsAsync(
            definition.Connection, cancellationToken);

        var remote = remoteTools.SingleOrDefault(t => t.Name == definition.RemoteName)
            ?? throw new InvalidOperationException("Configured MCP tool was not found.");

        var alias = ReserveUniqueName(definition.Name, names);
        return new NamedFunction(remote, alias, definition.Description);
    }

    private async Task<IList<McpClientTool>> DiscoverMcpToolsAsync(
        McpConnectionOptions connection,
        CancellationToken cancellationToken)
    {
        var client = await scope.GetOrCreateAsync(connection, cancellationToken);
        var key = McpConnectionIdentity.GetKey(connection);

        if (!_discovered.TryGetValue(key, out var remoteTools))
        {
            remoteTools = (await client.ListToolsAsync(cancellationToken: cancellationToken)).ToList();
            _discovered.Add(key, remoteTools);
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
            alias = name[..Math.Min(name.Length, ToolValidator.MaxToolNameLength - tail.Length)] + tail;
        }

        return alias;
    }

    private sealed class NamedFunction(AIFunction inner, string name, string description)
        : DelegatingAIFunction(inner)
    {
        public override string Name => name;
        public override string Description => description;
    }
}
