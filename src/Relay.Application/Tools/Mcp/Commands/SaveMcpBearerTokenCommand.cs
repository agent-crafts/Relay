using Relay.Application.Tools.Mcp.Helpers;
using Mediator;
using Relay.Application.Tools.Mcp.Queries;
using Relay.Domain.Enums;
using Relay.Domain.Extensions;
using Relay.Domain.Repositories;
using Relay.Domain.Services;

namespace Relay.Application.Tools.Mcp.Commands;

public sealed record SaveMcpBearerTokenCommand(Guid ServerId, string? BearerToken, DateTimeOffset? ExpiresAtUtc) : ICommand<McpAuthenticationResult>
{
    public override string ToString() => nameof(SaveMcpBearerTokenCommand);
}

public sealed class SaveMcpBearerTokenHandler(
    IMcpServerRepository servers,
    ISecretProtector protector,
    IUnitOfWork unitOfWork,
    DiscoverMcpToolsHandler discovery) : ICommandHandler<SaveMcpBearerTokenCommand, McpAuthenticationResult>
{
    public async ValueTask<McpAuthenticationResult> Handle(SaveMcpBearerTokenCommand command, CancellationToken token)
    {
        var (id, bearerToken, expiresAtUtc) = command;
        var serverEndpoint = await servers.GetEndpointAsync(id, token);
        if (serverEndpoint is null)
            return McpAuthenticationResult.ServerNotFound;

        if (!McpBearerTokenValidation.IsValid(bearerToken, expiresAtUtc))
            return McpAuthenticationResult.InvalidSettings;

        var endpoint = new Uri(serverEndpoint);
        if (endpoint.Port != 443 || endpoint.IsLoopback)
            return McpAuthenticationResult.InvalidSettings;

        try
        {
            await discovery.Handle(
                new DiscoverMcpToolsQuery(serverEndpoint, McpAuthenticationType.BearerToken, bearerToken, expiresAtUtc), token);
        }
        catch (Exception) when (!token.IsCancellationRequested)
        {
            return McpAuthenticationResult.ConnectionFailed;
        }

        return await unitOfWork.ExecuteAsync(async ct =>
        {
            var server = await servers.GetByIdAsync(id, ct);
            if (server is null)
                return McpAuthenticationResult.ServerNotFound;

            if (!McpBearerTokenValidation.IsValid(bearerToken, expiresAtUtc))
                return McpAuthenticationResult.InvalidSettings;

            var protectedToken = protector.Protect(bearerToken!, $"mcp:{id:D}:{endpoint.AbsoluteUri}");
            server.ConfigureBearerAuthentication(protectedToken, expiresAtUtc);

            return McpAuthenticationResult.Success;
        }, McpAuthenticationResult.Success, _ => McpAuthenticationResult.PersistenceConflict, token);
    }
}
