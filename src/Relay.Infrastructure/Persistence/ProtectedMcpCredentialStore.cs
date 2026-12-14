using Microsoft.AspNetCore.DataProtection;
using Relay.Domain.Repositories;
using Relay.Application.Tools.Mcp;
using Relay.Domain.Entities;

namespace Relay.Infrastructure.Persistence;

internal sealed class ProtectedMcpCredentialStore(IMcpCredentialRepository credentials, IMcpServerRepository servers, IDataProtectionProvider protection) : IMcpCredentialStore
{
    private IDataProtector Protector(Guid id, string endpoint) =>
        protection.CreateProtector("Relay.McpCredentials.v1", id.ToString("D"), endpoint);

    public async Task<McpCredentialMetadata?> GetMetadataAsync(Guid serverId, CancellationToken cancellationToken)
    {
        var record = await credentials.FindByServerIdAsync(serverId, cancellationToken);
        return record is null ? null : new McpCredentialMetadata(record.McpServerId, record.ExpiresAtUtc, record.Revoked);
    }

    public async Task SaveAsync(Guid serverId, Uri endpoint, string bearerToken, DateTimeOffset expiresAtUtc, CancellationToken cancellationToken)
    {
        if (!endpoint.IsAbsoluteUri || endpoint.Scheme != "https" || endpoint.Port != 443 ||
            endpoint.UserInfo.Length != 0 || endpoint.Fragment.Length != 0 || endpoint.IsLoopback ||
            string.IsNullOrWhiteSpace(bearerToken) || bearerToken.Length > 8192 ||
            bearerToken.Any(c => !(char.IsAsciiLetterOrDigit(c) || c is '-' or '.' or '_' or '~' or '+' or '/' or '=')) ||
            expiresAtUtc <= DateTimeOffset.UtcNow)
            throw new ArgumentException("Invalid credential settings.");

        var server = await servers.GetByIdAsync(serverId, cancellationToken);
        if (server is null || new Uri(server.Endpoint).AbsoluteUri != endpoint.AbsoluteUri)
            throw new UnauthorizedAccessException("Credential destination is not authorized.");

        var record = await credentials.GetByServerIdAsync(serverId, cancellationToken);
        if (record is null)
        {
            record = McpCredential.Create(serverId, Protector(serverId, endpoint.AbsoluteUri).Protect(bearerToken), expiresAtUtc);
            credentials.Add(record);
        }
        else record.Rotate(Protector(serverId, endpoint.AbsoluteUri).Protect(bearerToken), expiresAtUtc);
    }

    public async Task RevokeAsync(Guid serverId, CancellationToken cancellationToken)
    {
        var record = await credentials.GetByServerIdAsync(serverId, cancellationToken);
        if (record is null) return;
        record.Revoke();
    }

    public async Task<string> ResolveAsync(Guid serverId, Uri endpoint, CancellationToken cancellationToken)
    {
        var server = await servers.GetByIdAsync(serverId, cancellationToken);
        if (server is null || new Uri(server.Endpoint).AbsoluteUri != endpoint.AbsoluteUri)
            throw new UnauthorizedAccessException("Credential destination is not authorized.");
        var record = await credentials.FindByServerIdAsync(serverId, cancellationToken);
        if (record is null || record.Revoked || record.ExpiresAtUtc <= DateTimeOffset.UtcNow)
            throw new UnauthorizedAccessException("MCP credential is unavailable or unauthorized.");
        try { return Protector(serverId, endpoint.AbsoluteUri).Unprotect(record.ProtectedToken); }
        catch (System.Security.Cryptography.CryptographicException)
        { throw new UnauthorizedAccessException("MCP credential is unavailable or unauthorized."); }
    }
}
