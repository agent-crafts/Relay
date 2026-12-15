using YuMes.Application.Tools.Mcp.Helpers;
using Mediator;
using YuMes.Agentic.Abstractions.Mcp.Authentication;
using YuMes.Application.Tools.Mcp.Queries;
using YuMes.Domain.Enums;
using YuMes.Domain.Extensions;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;

namespace YuMes.Application.Tools.Mcp.Commands;

public sealed record SaveMcpCredentialCommand(Guid ServerId, McpAuthenticationType AuthenticationType, McpCredential Credential, DateTimeOffset? ExpiresAtUtc) : ICommand<McpAuthenticationResult>
{
    public override string ToString() => nameof(SaveMcpCredentialCommand);
}

public sealed class SaveMcpCredentialHandler(
    IMcpServerRepository servers,
    ISecretProtector protector,
    IUnitOfWork unitOfWork,
    DiscoverMcpToolsHandler discovery) : ICommandHandler<SaveMcpCredentialCommand, McpAuthenticationResult>
{
    public async ValueTask<McpAuthenticationResult> Handle(SaveMcpCredentialCommand command, CancellationToken token)
    {
        var (id, authenticationType, credential, expiresAtUtc) = command;
        var serverEndpoint = await servers.GetEndpointAsync(id, token);
        if (serverEndpoint is null)
            return McpAuthenticationResult.ServerNotFound;

        if (!McpCredentialValidation.IsValid(authenticationType, credential, expiresAtUtc))
            return McpAuthenticationResult.InvalidSettings;

        var endpoint = new Uri(serverEndpoint);
        if (endpoint.Port != 443 || endpoint.IsLoopback)
            return McpAuthenticationResult.InvalidSettings;

        try
        {
            await discovery.Handle(
                new DiscoverMcpToolsQuery(serverEndpoint, authenticationType, null, expiresAtUtc) { Credential = credential }, token);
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

            if (!McpCredentialValidation.IsValid(authenticationType, credential, expiresAtUtc))
                return McpAuthenticationResult.InvalidSettings;

            if ((server.AuthenticationType != McpAuthenticationType.None &&
                 server.AuthenticationType != authenticationType) ||
                new Uri(server.Endpoint).AbsoluteUri != endpoint.AbsoluteUri)
                return McpAuthenticationResult.InvalidSettings;

            var protectedCredential = McpCredentialProtection.Protect(protector, id, endpoint.AbsoluteUri, authenticationType, credential);
            server.ConfigureAuthentication(authenticationType, protectedCredential, expiresAtUtc);

            return McpAuthenticationResult.Success;
        }, McpAuthenticationResult.Success, _ => McpAuthenticationResult.PersistenceConflict, token);
    }
}
