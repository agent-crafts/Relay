using YuMes.Agentic.Mcp.Clients;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;
using YuMes.Agentic.Abstractions.Mcp;
using YuMes.Agentic.Abstractions.Tools;
using YuMes.Agentic.Tools;

namespace YuMes.Agentic.Mcp.Tools;

/// <summary>Creates authorized MCP functions and caches remote tools within an agent run.</summary>
internal sealed class McpToolFactory(McpClientScope scope) : IToolFactory
{
    private readonly Dictionary<McpConnectionIdentity, IList<McpClientTool>> _remoteToolsCache = new();

    public bool CanCreate(ToolDefinition definition) => definition is McpToolDefinition;

    public void Validate(ToolDefinition definition, HashSet<string> names) =>
        ValidateDefinition((McpToolDefinition)definition);

    public async Task<AIFunction> CreateAsync(
        ToolDefinition definition,
        HashSet<string> names,
        CancellationToken cancellationToken)
    {
        var mcpDefinition = (McpToolDefinition)definition;
        ValidateDefinition(mcpDefinition);

        // Authorize before connecting to the remote server.
        if (!await mcpDefinition.Authorize!(cancellationToken))
            throw new UnauthorizedAccessException("Tool access denied.");

        cancellationToken.ThrowIfCancellationRequested();

        var remoteTools = await GetRemoteToolsAsync(
            mcpDefinition.Connection, cancellationToken);

        var remoteTool = remoteTools.SingleOrDefault(tool => tool.Name == mcpDefinition.RemoteName)
            ?? throw new InvalidOperationException("Configured MCP tool was not found.");

        var alias = ReserveUniqueName(mcpDefinition.Name, names);
        var function = new NamedFunction(remoteTool, alias, mcpDefinition.Description);

        return new FunctionAccessGuard(
            function, mcpDefinition.Authorize!, mcpDefinition.AuthorizeArguments);
    }

    private static void ValidateDefinition(McpToolDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition.Connection, "mcp.Connection");
        ArgumentException.ThrowIfNullOrWhiteSpace(definition.RemoteName, "mcp.RemoteName");

        if (definition.Authorize is null)
            throw new UnauthorizedAccessException("MCP tool authorization is required.");
    }

    private async Task<IList<McpClientTool>> GetRemoteToolsAsync(
        McpConnectionOptions connection,
        CancellationToken cancellationToken)
    {
        var client = await scope.GetOrCreateAsync(connection, cancellationToken);
        var key = McpConnectionIdentity.From(connection);

        if (!_remoteToolsCache.TryGetValue(key, out var remoteTools))
        {
            remoteTools = (await client.ListToolsAsync(cancellationToken: cancellationToken)).ToList();
            _remoteToolsCache.Add(key, remoteTools);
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
            alias = name[..Math.Min(name.Length, ToolFactory.MaxToolNameLength - tail.Length)] + tail;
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
