using Relay.Domain.Entities;
using Relay.Domain.Enums;
using Relay.Domain.Repositories;
using Relay.Domain.Services;
using Relay.Application.Tools.Mcp.Queries;

namespace Relay.Application.Tools.Mcp.Commands;

public enum McpAuthenticationResult
{
    Success,
    ServerNotFound,
    InvalidSettings,
    ConnectionFailed
}

public sealed class ConfigureMcpAuthenticationHandler(
    IMcpServerRepository servers, ISecretProtector protector, IUnitOfWork unitOfWork,
    DiscoverMcpToolsHandler discovery)
{
    public async Task<McpAuthenticationResult> SaveBearerTokenAsync(Guid id, string? bearerToken,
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
        return await SaveAsync(token);
    }

    public async Task<McpAuthenticationResult> RemoveCredentialAsync(Guid id, CancellationToken token)
    {
        var server = await servers.GetByIdAsync(id, token);
        if (server is null) return McpAuthenticationResult.ServerNotFound;
        if (server.AuthenticationType != McpAuthenticationType.BearerToken)
            return McpAuthenticationResult.InvalidSettings;
        server.RemoveCredential();
        return await SaveAsync(token);
    }

    public async Task<McpAuthenticationResult> ConfigureAnonymousAsync(Guid id, CancellationToken token)
    {
        var server = await servers.GetByIdAsync(id, token);
        if (server is null) return McpAuthenticationResult.ServerNotFound;
        server.ConfigureAnonymousAuthentication();
        return await SaveAsync(token);
    }

    private async Task<McpAuthenticationResult> SaveAsync(CancellationToken token)
    {
        await unitOfWork.SaveChangesAsync(token);
        return McpAuthenticationResult.Success;
    }
}
