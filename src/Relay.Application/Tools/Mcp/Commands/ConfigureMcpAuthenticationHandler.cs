using Relay.Domain.Enums;
using Relay.Domain.Repositories;
using Relay.Domain.Services;

namespace Relay.Application.Tools.Mcp.Commands;

public sealed class ConfigureMcpAuthenticationHandler(IMcpServerRepository servers, ISecretProtector protector, IUnitOfWork unitOfWork)
{
    public async Task<bool> HandleAsync(Guid id, McpAuthenticationType authenticationType, string? bearerToken,
        DateTimeOffset? expiresAtUtc, bool removeCredential, CancellationToken token)
    {
        var server = await servers.GetByIdAsync(id, token);
        if (server is null) return false;
        if (authenticationType == McpAuthenticationType.None && !removeCredential)
            server.ConfigureAnonymousAuthentication();
        else if (authenticationType == McpAuthenticationType.BearerToken)
        {
            if (removeCredential)
            {
                if (server.AuthenticationType != authenticationType) return false;
                server.RemoveCredential();
            }
            else
            {
                if (string.IsNullOrWhiteSpace(bearerToken) || bearerToken.Length > 8192 ||
                    bearerToken.Any(c => !(char.IsAsciiLetterOrDigit(c) || c is '-' or '.' or '_' or '~' or '+' or '/' or '=')) ||
                    expiresAtUtc <= DateTimeOffset.UtcNow) return false;
                var endpoint = new Uri(server.Endpoint);
                if (endpoint.Port != 443 || endpoint.IsLoopback) return false;
                server.ConfigureBearerAuthentication(protector.Protect(bearerToken, $"mcp:{id:D}:{endpoint.AbsoluteUri}"), expiresAtUtc);
            }
        }
        else return false;
        await unitOfWork.SaveChangesAsync(token);
        return true;
    }
}
