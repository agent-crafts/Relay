using Relay.Agentic.Abstractions.Tools.Mcp;
using Relay.Domain.Entities;
using Relay.Domain.Enums;
using Relay.Domain.Extensions;
using Relay.Domain.Repositories;

namespace Relay.Application.Tools.Mcp;

public sealed class McpCatalogHandler(IMcpToolDiscovery discovery, IMcpServerRepository servers,
    IMcpToolRepository remoteTools, IToolRepository tools, IUnitOfWork work)
{
    public Task<IReadOnlyList<McpServer>> ListAsync(CancellationToken token) =>
        servers.ListAsync(0, 100, token);

    public Task<IReadOnlyList<McpServer>> ListByStatusAsync(bool? enabled, CancellationToken token) =>
        servers.ListByStatusAsync(enabled, token);

    public Task<McpServer?> GetAsync(Guid id, CancellationToken token) => servers.GetByIdAsync(id, token);

    public async Task<IReadOnlyList<McpTool>> ListToolsAsync(Guid id, CancellationToken token)
    {
        var active = (await tools.ListFilteredAsync(ToolType.Mcp, id, token)).Select(t => t.Id).ToHashSet();
        return (await remoteTools.ListByServerIdAsync(id, token)).Where(t => active.Contains(t.ToolId)).ToArray();
    }

    public Task<IReadOnlyList<Tool>> ListToolDetailsAsync(Guid id, CancellationToken token) =>
        tools.ListFilteredAsync(ToolType.Mcp, id, token);

    public async Task<bool> AddServerToolsAsync(Guid id, string[] selected, CancellationToken token)
    {
        if (selected.Length is 0 or > 100 || selected.Distinct(StringComparer.Ordinal).Count() != selected.Length) return false;
        var server = await servers.GetByIdAsync(id, token);
        if (server is null) return false;
        var discovered = await DiscoverAsync(server.Endpoint, token);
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

    public Task<bool> RemoveServerToolAsync(Guid id, Guid toolId, string confirmationName, CancellationToken token) =>
        work.ExecuteAsync(async ct =>
        {
            var remote = await remoteTools.GetByToolIdAsync(toolId, ct);
            if (remote is null || remote.McpServerId != id) return false;
            var tool = await tools.GetByIdAsync(toolId, ct);
            if (tool is null || !string.Equals(tool.DisplayName, confirmationName, StringComparison.Ordinal)) return false;
            tool.SoftDelete();
            return true;
        }, true, _ => false, token);

    public Task<IReadOnlyList<McpToolDescriptor>> DiscoverAsync(string endpoint, CancellationToken token) =>
        discovery.DiscoverAsync(new Uri(endpoint, UriKind.Absolute), token);

    public async Task<bool> ImportAsync(string name, string endpoint, string[] selected, CancellationToken token)
    {
        if (selected.Length is 0 or > 100 || selected.Distinct(StringComparer.Ordinal).Count() != selected.Length)
            return false;
        var server = McpServer.Create(name, new Uri(endpoint, UriKind.Absolute).AbsoluteUri);
        var discovered = await DiscoverAsync(server.Endpoint, token);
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

    public Task<bool> SetEnabledAsync(Guid id, bool enabled, CancellationToken token) =>
        work.ExecuteAsync(async ct =>
        {
            var server = await servers.GetByIdAsync(id, ct);
            if (server is null) return false;
            if (enabled) server.Enable(); else server.Disable();
            return true;
        }, true, _ => false, token);
}
