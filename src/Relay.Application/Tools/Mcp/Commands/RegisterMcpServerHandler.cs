using Relay.Domain.Entities;
using Relay.Domain.Enums;
using Relay.Domain.Repositories;
using Relay.Domain.Services;
using Relay.Agentic.Abstractions.Tools.Mcp;

namespace Relay.Application.Tools.Mcp.Commands;

public sealed class RegisterMcpServerHandler(IMcpServerRepository servers, ISecretProtector protector, IUnitOfWork unitOfWork)
{
    public async Task<Guid?> HandleAsync(string name, string endpoint, McpAuthenticationType authenticationType,
        string? bearerToken, DateTimeOffset? expiresAtUtc, CancellationToken token)
    {
        var server = McpServer.Create(name, endpoint);
        var connection = new McpConnectionDefinition(new Uri(server.Endpoint));
        if (await servers.SingleOrDefaultAsync(s => s.Endpoint == server.Endpoint, token) is not null)
            return null;
        switch (authenticationType)
        {
            case McpAuthenticationType.None:
                if (!string.IsNullOrEmpty(bearerToken) || expiresAtUtc is not null) return null;
                break;
            case McpAuthenticationType.BearerToken:
                if (!ConfigureBearer(server, connection, bearerToken, expiresAtUtc)) return null;
                break;
            default:
                return null;
        }
        server.Enable();
        servers.Add(server);
        await unitOfWork.SaveChangesAsync(token);
        return server.Id;
    }
    private bool ConfigureBearer(McpServer server, McpConnectionDefinition connection,
        string? bearerToken, DateTimeOffset? expiresAtUtc)
    {
        if (string.IsNullOrWhiteSpace(bearerToken) || bearerToken.Length > 8192 ||
            bearerToken.Any(c => !(char.IsAsciiLetterOrDigit(c) || c is '-' or '.' or '_' or '~' or '+' or '/' or '=')) ||
            expiresAtUtc <= DateTimeOffset.UtcNow) return false;
        server.ConfigureBearerAuthentication(protector.Protect(bearerToken, $"mcp:{server.Id:D}:{connection.Endpoint.AbsoluteUri}"), expiresAtUtc);
        return true;
    }
}
