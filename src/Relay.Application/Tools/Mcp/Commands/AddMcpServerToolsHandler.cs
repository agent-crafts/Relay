using Relay.Application.Tools.Mcp.Queries;
using Relay.Domain.Entities;
using Relay.Domain.Extensions;
using Relay.Domain.Repositories;

namespace Relay.Application.Tools.Mcp.Commands;

public sealed class AddMcpServerToolsHandler(
    DiscoverMcpServerToolsHandler discovery,
    IMcpServerRepository servers,
    IMcpToolRepository remoteTools,
    IToolRepository tools,
    IUnitOfWork unitOfWork)
{
    public async Task<bool> HandleAsync(Guid id, string[] selected, CancellationToken token)
    {
        if (!McpToolImport.IsValidSelection(selected))
            return false;

        var server = await servers.GetByIdAsync(id, token);
        if (server is null)
            return false;

        var discovered = await discovery.HandleAsync(server, token);

        return await unitOfWork.ExecuteAsync(async ct =>
        {
            var existing = await remoteTools.ListByServerIdAsync(id, ct);
            var entries = new List<(Tool Tool, McpTool Remote, McpTool? Previous)>();

            foreach (var name in selected)
            {
                var descriptor = discovered.SingleOrDefault(candidate => candidate.Name == name);
                if (descriptor is null || !McpToolImport.IsValidName(name))
                    return false;

                var previous = existing.SingleOrDefault(candidate => candidate.RemoteName == name);
                if (previous is not null && await tools.GetByIdAsync(previous.ToolId, ct) is not null)
                    return false;

                var (tool, remote) = McpToolImport.CreateEntry(server, descriptor);
                entries.Add((tool, remote, previous));
            }

            foreach (var (tool, remote, previous) in entries)
            {
                if (previous is not null)
                    remoteTools.Remove(previous);

                tools.Add(tool);
                remoteTools.Add(remote);
            }

            return true;
        }, true, _ => false, token);
    }
}
