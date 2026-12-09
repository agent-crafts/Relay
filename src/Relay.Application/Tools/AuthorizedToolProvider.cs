using Relay.Agentic.Abstractions.Tools;
using Relay.Agentic.Abstractions.Tools.Native;
using Relay.Agentic.Abstractions.Tools.Mcp;
using Relay.Domain.Enums;
using Relay.Domain.Repositories;

namespace Relay.Application.Tools;

public sealed class AuthorizedToolProvider(IToolRepository catalog, IEnumerable<INativeToolDefinition> nativeTools)
{
    public async Task<IReadOnlyList<ToolDefinition>> ResolveAsync(Guid agentId, Guid userId, CancellationToken token)
    {
        var allowed = await catalog.ListAuthorizedAsync(agentId, userId, token);
        var native = nativeTools.Select(p => p.GetDefinition()).ToDictionary(t => t.Name, StringComparer.Ordinal);
        var result = new List<ToolDefinition>();
        // Serialize authorization reads on the scoped EF context even if the runtime invokes tools concurrently.
        var gate = new SemaphoreSlim(1, 1);
        foreach (var entry in allowed)
        {
            ToolDefinition? definition = entry.Type switch
            {
                ToolType.Native => native.GetValueOrDefault(entry.Name),
                ToolType.Mcp when entry.Endpoint is not null && entry.RemoteName is not null =>
                    new McpToolDefinition(entry.Name, entry.Description, new Uri(entry.Endpoint), entry.RemoteName),
                _ => null
            };
            if (definition is null) continue;
            result.Add(definition with
            {
                Authorize = async ct =>
                {
                    await gate.WaitAsync(ct);
                    try
                    {
                        return (await catalog.ListAuthorizedAsync(agentId, userId, ct)).Contains(entry);
                    }
                    finally { gate.Release(); }
                }
            });
        }
        return result;
    }
}
