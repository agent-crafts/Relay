using Relay.Domain.Repositories;
using Relay.Domain.Enums;
using Relay.Domain.Services;
using Relay.Application.Tools.Mcp.Queries;

namespace Relay.Application.Tools.Mcp.Commands;

public sealed class SaveMcpBearerTokenHandler(IMcpServerRepository servers, ISecretProtector protector, IUnitOfWork unitOfWork,
    DiscoverMcpToolsHandler discovery)
{
    public async Task<McpAuthenticationResult> HandleAsync(Guid id, string? bearerToken,
        DateTimeOffset? expiresAtUtc, CancellationToken token)
    {
        var server = await servers.GetByIdAsync(id, token);
        if (server is null) return McpAuthenticationResult.ServerNotFound;
        if (!McpBearerTokenValidation.IsValid(bearerToken, expiresAtUtc))
            return McpAuthenticationResult.InvalidSettings;

        var endpoint = new Uri(server.Endpoint);
        if (endpoint.Port != 443 || endpoint.IsLoopback)
            return McpAuthenticationResult.InvalidSettings;

        try
        {
            await discovery.HandleAsync(server.Endpoint, McpAuthenticationType.BearerToken,
                bearerToken, expiresAtUtc, token);
        }
        catch (Exception) when (!token.IsCancellationRequested)
        {
            return McpAuthenticationResult.ConnectionFailed;
        }

        server.ConfigureBearerAuthentication(
            protector.Protect(bearerToken!, $"mcp:{id:D}:{endpoint.AbsoluteUri}"), expiresAtUtc);
        await unitOfWork.SaveChangesAsync(token);
        return McpAuthenticationResult.Success;
    }
}
