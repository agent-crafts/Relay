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
        return await db.Set<McpCredentialRecord>().AsNoTracking().Where(x => x.ServerId == serverId)
            .Select(x => new McpCredentialMetadata(x.ServerId, x.ExpiresAtUtc, x.Revoked))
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

        var record = await db.Set<McpCredentialRecord>().SingleOrDefaultAsync(x => x.ServerId == serverId, cancellationToken);
        if (record is null)
        {
            record = new McpCredentialRecord { ServerId = serverId };
            db.Add(record);
        }
        record.Endpoint = endpoint.AbsoluteUri;
        record.ProtectedToken = Protector(serverId, record.Endpoint).Protect(bearerToken);
        record.ExpiresAtUtc = expiresAtUtc.ToUniversalTime();
        record.Revoked = false;
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task RevokeAsync(Guid serverId, CancellationToken cancellationToken)
    {
        var record = await db.Set<McpCredentialRecord>().SingleOrDefaultAsync(x => x.ServerId == serverId, cancellationToken);
        if (record is null) return;
        record.Revoked = true;
        record.ProtectedToken = "";
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<string> ResolveAsync(Guid serverId, Uri endpoint, CancellationToken cancellationToken)
    {
        var record = await db.Set<McpCredentialRecord>().AsNoTracking().SingleOrDefaultAsync(x => x.ServerId == serverId, cancellationToken);
        if (record is null || record.Revoked || record.ExpiresAtUtc <= DateTimeOffset.UtcNow ||
            record.Endpoint != endpoint.AbsoluteUri)
            throw new UnauthorizedAccessException("MCP credential is unavailable or unauthorized.");
        try { return Protector(serverId, record.Endpoint).Unprotect(record.ProtectedToken); }
        catch (System.Security.Cryptography.CryptographicException)
        { throw new UnauthorizedAccessException("MCP credential is unavailable or unauthorized."); }
    }
}
