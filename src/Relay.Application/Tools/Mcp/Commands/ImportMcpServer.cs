using Relay.Agentic.Abstractions.Tools.Mcp;
using Relay.Domain.Entities;
using Relay.Domain.Enums;
using Relay.Domain.Extensions;
using Relay.Domain.Repositories;
using Relay.Application.Tools.Mcp.Queries;

namespace Relay.Application.Tools.Mcp.Commands;

public sealed class ImportMcpServerHandler(DiscoverMcpToolsHandler discovery, IMcpServerRepository servers, IMcpToolRepository remoteTools, IToolRepository tools, IUnitOfWork work)
{
    public async Task<bool> HandleAsync(string name, string endpoint, string[] selected, CancellationToken token)
    {
        if (selected.Length is 0 or > 100 || selected.Distinct(StringComparer.Ordinal).Count() != selected.Length)
            return false;
        var server = McpServer.Create(name, new Uri(endpoint, UriKind.Absolute).AbsoluteUri);
        var discovered = await discovery.HandleAsync(server.Endpoint, token);
        var entries = new List<(Tool Tool, McpTool Remote)>();
        foreach (var remoteName in selected)
        {
            var descriptor = discovered.SingleOrDefault(t => t.Name == remoteName);
            if (descriptor is null) return false;
            if (string.IsNullOrWhiteSpace(remoteName) || remoteName.Length > Tool.NameLimit ||
                remoteName.Any(c => !char.IsAsciiLetterOrDigit(c) && c != '_' && c != '-')) return false;
            var displayName = System.Globalization.CultureInfo.InvariantCulture.TextInfo.ToTitleCase(remoteName.Replace('_', ' '));
            var tool = Tool.Create(remoteName, displayName,
                string.IsNullOrWhiteSpace(descriptor.Description) ? remoteName : descriptor.Description,
                ToolType.Mcp, descriptor.InputSchema);
            entries.Add((tool, McpTool.Create(tool, server, remoteName)));
        }
        return await work.ExecuteAsync(async ct =>
        {
            if (await servers.SingleOrDefaultAsync(s => s.Endpoint == server.Endpoint, ct) is not null)
                return false;
            servers.Add(server);
            foreach (var entry in entries)
            {
                tools.Add(entry.Tool);
                remoteTools.Add(entry.Remote);
            }
            return true;
        }, true, _ => false, token);
    }
}
