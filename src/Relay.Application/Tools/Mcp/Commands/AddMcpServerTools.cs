using Relay.Agentic.Abstractions.Tools.Mcp;
using Relay.Domain.Entities;
using Relay.Domain.Enums;
using Relay.Domain.Extensions;
using Relay.Domain.Repositories;
using Relay.Application.Tools.Mcp.Queries;

namespace Relay.Application.Tools.Mcp.Commands;

public sealed class AddMcpServerToolsHandler(DiscoverMcpToolsHandler discovery, IMcpServerRepository servers, IMcpToolRepository remoteTools, IToolRepository tools, IUnitOfWork work)
{
    public async Task<bool> HandleAsync(Guid id, string[] selected, CancellationToken token)
    {
        if (selected.Length is 0 or > 100 || selected.Distinct(StringComparer.Ordinal).Count() != selected.Length) return false;
        var server = await servers.GetByIdAsync(id, token);
        if (server is null) return false;
        var discovered = await discovery.HandleAsync(server.Endpoint, token);
        return await work.ExecuteAsync(async ct =>
        {
            var existing = await remoteTools.ListByServerIdAsync(id, ct);
            var entries = new List<(Tool Tool, McpTool Remote)>();
            foreach (var name in selected)
            {
                var descriptor = discovered.SingleOrDefault(t => t.Name == name);
                if (descriptor is null || string.IsNullOrWhiteSpace(name) || name.Length > Tool.NameLimit ||
                    name.Any(c => !char.IsAsciiLetterOrDigit(c) && c != '_' && c != '-')) return false;
                var previous = existing.SingleOrDefault(t => t.RemoteName == name);
                if (previous is not null && await tools.GetByIdAsync(previous.ToolId, ct) is not null) return false;
                var displayName = System.Globalization.CultureInfo.InvariantCulture.TextInfo.ToTitleCase(name.Replace('_', ' '));
                var tool = Tool.Create(name, displayName, string.IsNullOrWhiteSpace(descriptor.Description) ? name : descriptor.Description,
                    ToolType.Mcp, descriptor.InputSchema);
                entries.Add((tool, McpTool.Create(tool, server, name)));
            }
            foreach (var entry in entries)
            {
                var previous = existing.SingleOrDefault(t => t.RemoteName == entry.Remote.RemoteName);
                if (previous is not null) remoteTools.Remove(previous);
                tools.Add(entry.Tool);
                remoteTools.Add(entry.Remote);
            }
            return true;
        }, true, _ => false, token);
    }
}
