using System.Security.Claims;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.DataProtection;
using Relay.Domain.Enums;
using Relay.Web.Authentication;

namespace Relay.IntegrationTests.Web;

public sealed class McpRegistrationTicketProtectorTests
{
    [Fact]
    public void Reads_a_ticket_created_with_the_existing_registration_purpose_and_payload()
    {
        var dataProtection = new EphemeralDataProtectionProvider();
        var protector = new McpRegistrationTicketProtector(dataProtection);
        var pending = new PendingMcpConnection("Test server", "https://example.org/mcp",
            McpAuthenticationType.BearerToken, "test-token", new DateTimeOffset(2030, 1, 1, 0, 0, 0, TimeSpan.Zero));
        var originalPayload = JsonSerializer.Serialize(new
        {
            pending.Name,
            pending.Endpoint,
            pending.AuthenticationType,
            pending.BearerToken,
            pending.ExpiresAtUtc
        });

        var ticket = dataProtection.CreateProtector("Relay.McpRegistration.v1", "owner")
            .ToTimeLimitedDataProtector()
            .Protect(originalPayload, TimeSpan.FromMinutes(10));

        Assert.Equal(pending, protector.Unprotect(Principal("owner"), ticket));
    }

    [Fact]
    public void A_new_ticket_round_trips_only_for_the_owner_who_created_it()
    {
        var protector = new McpRegistrationTicketProtector(new EphemeralDataProtectionProvider());
        var owner = Principal("owner");
        var pending = new PendingMcpConnection("Test server", "https://example.org/mcp",
            McpAuthenticationType.None, null, null);

        var ticket = protector.Protect(owner, pending);

        Assert.Equal(pending, protector.Unprotect(owner, ticket));
        Assert.Throws<CryptographicException>(() => protector.Unprotect(Principal("other-owner"), ticket));
    }

    private static ClaimsPrincipal Principal(string id) =>
        new(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, id)], "Test"));
}
