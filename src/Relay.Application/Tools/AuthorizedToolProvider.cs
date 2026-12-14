using Relay.Agentic.Abstractions.Tools;
using Microsoft.Extensions.Configuration;
using Relay.Agentic.Abstractions.Tools.Mcp;
using Relay.Domain.Enums;
using Relay.Application.Tools.Mcp;
using Relay.Domain.Repositories;

namespace Relay.Application.Tools;

/// <summary>Resolves application-authorized tools and supplies invocation-time authorization callbacks.</summary>
public sealed class AuthorizedToolProvider(
    IToolRepository catalog,
    IEnumerable<IToolDefinitionProvider> nativeTools,
    IConfiguration? configuration = null)
{
    /// <summary>Returns the tools available to the specified agent and user.</summary>
    public async Task<IReadOnlyList<AgentToolDefinition>> ResolveAsync(
        Guid agentId, Guid userId, CancellationToken token)
    {
        var allowed = await catalog.ListAuthorizedAsync(agentId, userId, token);
        var native = nativeTools.Select(provider => provider.GetDefinition())
            .ToDictionary(definition => definition.Name, StringComparer.Ordinal);
        var result = new List<AgentToolDefinition>(allowed.Count);

        // Serialize authorization reads on the scoped EF context.
        var gate = new SemaphoreSlim(1, 1);

        foreach (var entry in allowed)
        {
            var definition = ResolveDefinition(entry, native);
            if (definition is McpToolDefinition mcp)
            {
                var reference = GetCredentialReference(entry, agentId, userId);
                if (reference is not null)
                {
                    if (mcp.Endpoint.AbsoluteUri != "https://api.githubcopilot.com/mcp/" ||
                        mcp.RemoteName is not ("issue_read" or "get_file_contents"))
                        continue;

                    definition = mcp with
                    {
                        CredentialReference = reference,
                        AuthorizeArguments = args => GitHubReadPolicy.Allows(mcp.RemoteName,
                            configuration?[$"McpRepositoryGrants:{agentId:D}:{userId:D}:{entry.Id:D}"], args)
                    };
                }
            }
            if (definition is null)
                continue;

            var expectedReference = (definition as McpToolDefinition)?.CredentialReference;
            result.Add(definition with
            {
                Authorize = ct => AuthorizeAsync(entry, agentId, userId, expectedReference, gate, ct)
            });
        }

        return result.AsReadOnly();
    }

    private static AgentToolDefinition? ResolveDefinition(
        AuthorizedTool entry,
        IReadOnlyDictionary<string, ToolDefinition> native)
    {
        return entry.Type switch
        {
            ToolType.Native => native.GetValueOrDefault(entry.Name),
            ToolType.Mcp when entry.Endpoint is not null && entry.RemoteName is not null =>
                new McpToolDefinition(entry.Name, entry.Description, new Uri(entry.Endpoint), entry.RemoteName),
            _ => null
        };
    }

    private string? GetCredentialReference(AuthorizedTool entry, Guid agentId, Guid userId) =>
        configuration?[$"McpCredentialGrants:{agentId:D}:{userId:D}:{entry.Id:D}"];

    private async Task<bool> AuthorizeAsync(
        AuthorizedTool entry,
        Guid agentId,
        Guid userId,
        string? expectedReference,
        SemaphoreSlim gate,
        CancellationToken token)
    {
        await gate.WaitAsync(token);
        try
        {
            if (entry.Type == ToolType.Mcp && !string.Equals(expectedReference,
                GetCredentialReference(entry, agentId, userId), StringComparison.Ordinal))
                return false;

            return await catalog.IsAuthorizedAsync(entry, agentId, userId, token);
        }
        finally
        {
            gate.Release();
        }
    }
}
