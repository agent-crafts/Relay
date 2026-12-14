using Microsoft.AspNetCore.DataProtection;
using Relay.Domain.Services;

namespace Relay.Infrastructure.Security;

internal sealed class DataProtectionSecretProtector(IDataProtectionProvider provider) : ISecretProtector
{
    public string Protect(string secret, string purpose) =>
        provider.CreateProtector("Relay.Secrets.v1", purpose).Protect(secret);

    public string Unprotect(string protectedSecret, string purpose) =>
        provider.CreateProtector("Relay.Secrets.v1", purpose).Unprotect(protectedSecret);
}
