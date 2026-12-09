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

    public Task<McpServer?> GetAsync(Guid id, CancellationToken token) => servers.GetByIdAsync(id, token);

    public Task<IReadOnlyList<McpTool>> ListToolsAsync(Guid id, CancellationToken token) =>
        remoteTools.ListByServerIdAsync(id, token);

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
            var identifier = "mcp_" + Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(
                System.Text.Encoding.UTF8.GetBytes(server.Endpoint + "\n" + remoteName))).ToLowerInvariant()[..24];
            var displayName = System.Globalization.CultureInfo.InvariantCulture.TextInfo.ToTitleCase(remoteName.Replace('_', ' '));
            var tool = Tool.Create(identifier, displayName,
                string.IsNullOrWhiteSpace(descriptor.Description) ? remoteName : descriptor.Description,
                ToolType.Mcp, descriptor.InputSchema);
            entries.Add((tool, McpTool.Create(tool, server, remoteName)));
        }
        return await work.ExecuteAsync(async ct =>
        {
            if (await servers.SingleOrDefaultAsync(s => s.Endpoint == server.Endpoint, ct) is not null)
                return false;
            foreach (var entry in entries)
                if (await tools.GetByNameIncludingDeletedAsync(entry.Tool.Name, ct) is not null) return false;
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
