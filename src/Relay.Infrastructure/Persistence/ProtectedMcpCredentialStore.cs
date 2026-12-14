using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Relay.Application.Tools.Mcp;
using Relay.Domain.Entities;

namespace Relay.Infrastructure.Persistence;

internal sealed class ProtectedMcpCredentialStore(RelayDbContext db, IDataProtectionProvider protection) : IMcpCredentialStore
{
    private IDataProtector Protector(Guid id, string endpoint) =>
        protection.CreateProtector("Relay.McpCredentials.v1", id.ToString("D"), endpoint);

    public async Task<McpCredentialMetadata?> GetMetadataAsync(Guid serverId, CancellationToken cancellationToken)
    {
        return await db.Set<McpCredential>().AsNoTracking().Where(x => x.McpServerId == serverId)
            .Select(x => new McpCredentialMetadata(x.McpServerId, x.ExpiresAtUtc, x.Revoked))
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task SaveAsync(Guid serverId, Uri endpoint, string bearerToken, DateTimeOffset expiresAtUtc, CancellationToken cancellationToken)
    {
        if (!endpoint.IsAbsoluteUri || endpoint.Scheme != "https" || endpoint.Port != 443 ||
            endpoint.UserInfo.Length != 0 || endpoint.Fragment.Length != 0 || endpoint.IsLoopback ||
            string.IsNullOrWhiteSpace(bearerToken) || bearerToken.Length > 8192 ||
            bearerToken.Any(c => !(char.IsAsciiLetterOrDigit(c) || c is '-' or '.' or '_' or '~' or '+' or '/' or '=')) ||
            expiresAtUtc <= DateTimeOffset.UtcNow)
            throw new ArgumentException("Invalid credential settings.");

        var server = await db.Set<McpServer>().AsNoTracking().SingleOrDefaultAsync(x => x.Id == serverId, cancellationToken);
        if (server is null || new Uri(server.Endpoint).AbsoluteUri != endpoint.AbsoluteUri)
            throw new UnauthorizedAccessException("Credential destination is not authorized.");

        var record = await db.Set<McpCredential>().SingleOrDefaultAsync(x => x.McpServerId == serverId, cancellationToken);
        if (record is null)
        {
            record = McpCredential.Create(serverId, endpoint.AbsoluteUri, Protector(serverId, endpoint.AbsoluteUri).Protect(bearerToken), expiresAtUtc);
            db.Add(record);
        }
        else record.Rotate(endpoint.AbsoluteUri, Protector(serverId, endpoint.AbsoluteUri).Protect(bearerToken), expiresAtUtc);
    }

    public async Task RevokeAsync(Guid serverId, CancellationToken cancellationToken)
    {
        var record = await db.Set<McpCredential>().SingleOrDefaultAsync(x => x.McpServerId == serverId, cancellationToken);
        if (record is null) return;
        record.Revoke();
    }

    public async Task<string> ResolveAsync(Guid serverId, Uri endpoint, CancellationToken cancellationToken)
    {
        var record = await db.Set<McpCredential>().AsNoTracking().SingleOrDefaultAsync(x => x.McpServerId == serverId, cancellationToken);
        if (record is null || record.Revoked || record.ExpiresAtUtc <= DateTimeOffset.UtcNow ||
            record.Endpoint != endpoint.AbsoluteUri)
            throw new UnauthorizedAccessException("MCP credential is unavailable or unauthorized.");
        try { return Protector(serverId, record.Endpoint).Unprotect(record.ProtectedToken); }
        catch (System.Security.Cryptography.CryptographicException)
        { throw new UnauthorizedAccessException("MCP credential is unavailable or unauthorized."); }
    }
}
