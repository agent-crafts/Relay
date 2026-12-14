using Relay.Application.Tools.Mcp.Queries;
using Relay.Domain.Entities;
using Relay.Domain.Enums;
using Relay.Domain.Extensions;
using Relay.Domain.Repositories;
using Relay.Domain.Services;

namespace Relay.Application.Tools.Mcp.Commands;

public sealed class ImportMcpServerHandler(
    DiscoverMcpToolsHandler discovery,
    IMcpServerRepository servers,
    IMcpToolRepository remoteTools,
    IToolRepository tools,
    IUnitOfWork unitOfWork,
    ISecretProtector? protector = null)
{
    public async Task<bool> HandleAsync(
        string name,
        string endpoint,
        string[] selected,
        CancellationToken token,
        McpAuthenticationType authenticationType = McpAuthenticationType.None,
        string? bearerToken = null,
        DateTimeOffset? expiresAtUtc = null)
    {
        if (!McpToolImport.IsValidSelection(selected))
            return false;

        var server = McpServer.Create(name, new Uri(endpoint, UriKind.Absolute).AbsoluteUri);
        var discovered = await discovery.HandleAsync(server.Endpoint, authenticationType, bearerToken, expiresAtUtc, token);

        if (authenticationType == McpAuthenticationType.BearerToken)
        {
            if (protector is null)
                return false;

            var protectedToken = protector.Protect(bearerToken!, $"mcp:{server.Id:D}:{server.Endpoint}");
            server.ConfigureBearerAuthentication(protectedToken, expiresAtUtc);
        }

        var entries = new List<(Tool Tool, McpTool Remote)>();

        foreach (var remoteName in selected)
        {
            var descriptor = discovered.SingleOrDefault(tool => tool.Name == remoteName);
            if (descriptor is null || !McpToolImport.IsValidName(remoteName))
                return false;

            entries.Add(McpToolImport.CreateEntry(server, descriptor));
        }

        return await unitOfWork.ExecuteAsync(async ct =>
        {
            if (await servers.SingleOrDefaultAsync(candidate => candidate.Endpoint == server.Endpoint, ct) is not null)
                return false;

            servers.Add(server);

            foreach (var (tool, remote) in entries)
            {
                tools.Add(tool);
                remoteTools.Add(remote);
            }

            return true;
        }, true, _ => false, token);
    }
}
