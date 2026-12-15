using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.DataProtection;

namespace YuMes.Web.Authentication;

public sealed class McpRegistrationTicketProtector(IDataProtectionProvider dataProtection)
{
    private static readonly TimeSpan TicketLifetime = TimeSpan.FromMinutes(10);

    public string Protect(ClaimsPrincipal user, PendingMcpConnection connection) =>
        GetProtector(user).Protect(JsonSerializer.Serialize(connection), TicketLifetime);

    public PendingMcpConnection? Unprotect(ClaimsPrincipal user, string ticket) =>
        JsonSerializer.Deserialize<PendingMcpConnection>(GetProtector(user).Unprotect(ticket));

    private ITimeLimitedDataProtector GetProtector(ClaimsPrincipal user)
    {
        var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? throw new UnauthorizedAccessException();

        return dataProtection.CreateProtector("YuMes.McpRegistration.v1", userId).ToTimeLimitedDataProtector();
    }
}
