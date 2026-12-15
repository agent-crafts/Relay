using Relay.Agentic.Abstractions.Mcp;
using Relay.Agentic.Abstractions.Tools;
using Relay.Agentic.Abstractions.Tools.Mcp;
using Relay.Domain.Enums;
using Relay.Domain.Repositories;

namespace Relay.Application.Tools;

/// <summary>Resolves application-authorized tools and supplies invocation-time authorization callbacks.</summary>
public sealed class AuthorizedToolProvider(
    IToolRepository catalog,
    IEnumerable<IFunctionProvider> nativeTools)
{
    /// <summary>Returns the tools available to the specified agent and user.</summary>
    public async Task<IReadOnlyList<ToolDefinition>> ResolveAsync(
        Guid agentId, Guid userId, CancellationToken token)
    {
        var allowed = await catalog.ListAuthorizedAsync(agentId, userId, token);
        var native = nativeTools.Select(provider => provider.GetDefinition())
            .ToDictionary(definition => definition.Name, StringComparer.Ordinal);
        var result = new List<ToolDefinition>(allowed.Count);

        // Serialize authorization reads on the scoped EF context.
        var gate = new SemaphoreSlim(1, 1);

        foreach (var entry in allowed)
        {
            var definition = ResolveDefinition(entry, native);
            if (definition is null)
                continue;

            result.Add(definition with
            {
                Authorize = ct => AuthorizeAsync(entry, agentId, userId, gate, ct)
            });
        }

        return result.AsReadOnly();
    }

    private static ToolDefinition? ResolveDefinition(
        AuthorizedTool entry,
        IReadOnlyDictionary<string, FunctionDefinition> native)
    {
        return entry.Type switch
        {
            ToolType.Native => native.GetValueOrDefault(entry.Name),
            ToolType.Mcp when entry.Endpoint is not null && entry.RemoteName is not null &&
                entry.ServerId is not null && entry.AuthenticationType == McpAuthenticationType.None =>
                new McpToolDefinition(entry.Name, entry.Description,
                    new McpConnectionDefinition(new Uri(entry.Endpoint)), entry.RemoteName),
            ToolType.Mcp when entry.Endpoint is not null && entry.RemoteName is not null &&
                entry.ServerId is not null && entry.AuthenticationType is (McpAuthenticationType.BearerToken or McpAuthenticationType.Basic or McpAuthenticationType.ApiKey) =>
                new McpToolDefinition(entry.Name, entry.Description,
                    new McpConnectionDefinition(new Uri(entry.Endpoint), entry.ServerId.Value.ToString("D")), entry.RemoteName),
            _ => null
        };
    }

    private async Task<bool> AuthorizeAsync(
        AuthorizedTool entry,
        Guid agentId,
        Guid userId,
        SemaphoreSlim gate,
        CancellationToken token)
    {
        await gate.WaitAsync(token);
        try
        {
            return await catalog.IsAuthorizedAsync(entry, agentId, userId, token);
        }
        finally
        {
            gate.Release();
        }
    }
}
