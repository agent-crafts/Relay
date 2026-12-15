using Microsoft.AspNetCore.DataProtection;
using YuMes.Domain.Services;

namespace YuMes.Infrastructure.Security;

internal sealed class DataProtectionSecretProtector(IDataProtectionProvider provider) : ISecretProtector
{
    public string Protect(string secret, string purpose) =>
        provider.CreateProtector("YuMes.Secrets.v1", purpose).Protect(secret);

    public string Unprotect(string protectedSecret, string purpose) =>
        provider.CreateProtector("YuMes.Secrets.v1", purpose).Unprotect(protectedSecret);
}
