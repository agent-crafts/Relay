using Relay.Application.Tools.Mcp.Helpers;
using Relay.Agentic.Abstractions.Tools.Mcp;
using Relay.Domain.Entities;
using Relay.Domain.Enums;
using Relay.Domain.Extensions;
using Relay.Domain.Repositories;
using Relay.Domain.Services;

namespace Relay.Application.Tools.Mcp.Commands;

public sealed class RegisterMcpServerHandler(
    IMcpServerRepository servers,
    ISecretProtector protector,
    IUnitOfWork unitOfWork)
{
    public Task<Guid?> HandleAsync(
        string name,
        string endpoint,
        McpAuthenticationType authenticationType,
        string? bearerToken,
        DateTimeOffset? expiresAtUtc,
        CancellationToken token)
    {
        var server = McpServer.Create(name, endpoint);
        var connection = new McpConnectionDefinition(new Uri(server.Endpoint));

        return unitOfWork.ExecuteAsync<Guid?>(async ct =>
        {
            if (await servers.SingleOrDefaultAsync(candidate => candidate.Endpoint == server.Endpoint, ct) is not null)
                return null;

            switch (authenticationType)
            {
                case McpAuthenticationType.None:
                    if (!string.IsNullOrEmpty(bearerToken) || expiresAtUtc is not null)
                        return null;
                    break;

                case McpAuthenticationType.BearerToken:
                    if (!McpBearerTokenValidation.IsValid(bearerToken, expiresAtUtc))
                        return null;

                    var protectedToken = protector.Protect(bearerToken!, $"mcp:{server.Id:D}:{connection.Endpoint.AbsoluteUri}");
                    server.ConfigureBearerAuthentication(protectedToken, expiresAtUtc);
                    break;

                default:
                    return null;
            }

            server.Enable();
            servers.Add(server);

            return server.Id;
        }, server.Id, _ => null, token);
    }
}
