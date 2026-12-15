using Relay.Agentic.Abstractions.Mcp.Authentication;
using System.Net;
using System.Security.Claims;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Relay.Agentic.Abstractions.Mcp;
using Relay.Domain.Entities;
using Relay.Domain.Repositories;
using Relay.IntegrationTests.Repositories;

namespace Relay.IntegrationTests.Web;

public sealed class McpServerMediatorTests
{
    private const string TestToken = "test-token";

    [PostgreSqlFact]
    public async Task Owner_can_enable_a_server_and_test_it_with_saved_authentication()
    {
        var owner = User.CreateOwner("mcp-test-owner", "mcp-owner@example.org");
        var server = McpServer.Create($"MCP test {Guid.NewGuid():N}", "https://example.org/mcp");
        var connectionString = Environment.GetEnvironmentVariable("RELAY_TEST_POSTGRES");

        await using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(
                new Dictionary<string, string?> { ["ConnectionStrings:Relay"] = connectionString }));
            builder.ConfigureServices(services =>
            {
                services.AddScoped<IUserRepository>(_ => new UserAccessTests.DirectoryStub(owner));
                services.AddScoped<IProjectRepository, TestProjects>();
                services.AddSingleton<IMcpToolDiscovery, TestDiscovery>();
            });
        });

        await using (var scope = factory.Services.CreateAsyncScope())
        {
            scope.ServiceProvider.GetRequiredService<IMcpServerRepository>().Add(server);
            await scope.ServiceProvider.GetRequiredService<IUnitOfWork>().SaveChangesAsync();
        }

        try
        {
            using var client = CreateOwnerClient(factory, owner);
            const string catalog = "/studio/mcp-servers";
            var profile = $"{catalog}/{server.Id}";

            Assert.Contains(server.Name, await client.GetStringAsync($"{catalog}?enabled=false"));
            Assert.DoesNotContain(server.Name, await client.GetStringAsync($"{catalog}?enabled=true"));

            var profileHtml = await client.GetStringAsync(profile);
            var antiforgeryToken = Regex.Match(profileHtml, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"").Groups[1].Value;
            Assert.NotEmpty(antiforgeryToken);

            using var form = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = antiforgeryToken,
                ["confirmationName"] = server.Name,
                ["enabled"] = "true"
            });
            using var response = await client.PostAsync($"{profile}/status", form);

            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.Equal(profile, response.Headers.Location?.OriginalString);
            Assert.Contains(server.Name, await client.GetStringAsync($"{catalog}?enabled=true"));
            Assert.DoesNotContain(server.Name, await client.GetStringAsync($"{catalog}?enabled=false"));

            using var authenticationForm = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = antiforgeryToken,
                ["authenticationType"] = "BearerToken",
                ["bearerToken"] = TestToken
            });
            using var authenticationResponse = await client.PostAsync($"{profile}/authentication", authenticationForm);

            Assert.Equal(HttpStatusCode.Redirect, authenticationResponse.StatusCode);
            Assert.Contains("Authentication updated.", await client.GetStringAsync(authenticationResponse.Headers.Location));

            using var testForm = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = antiforgeryToken
            });
            using var testResponse = await client.PostAsync($"{profile}/test", testForm);

            Assert.Equal(HttpStatusCode.Redirect, testResponse.StatusCode);
            Assert.Contains("1 tools discovered.", await client.GetStringAsync(profile));
        }
        finally
        {
            await using var scope = factory.Services.CreateAsyncScope();
            var servers = scope.ServiceProvider.GetRequiredService<IMcpServerRepository>();

            if (await servers.GetByIdAsync(server.Id) is { } saved)
            {
                servers.Remove(saved);
                await scope.ServiceProvider.GetRequiredService<IUnitOfWork>().SaveChangesAsync();
            }
        }
    }

    private sealed class TestDiscovery : IMcpToolDiscovery
    {
        public Task<IReadOnlyList<McpToolDescriptor>> DiscoverAsync(Uri endpoint, CancellationToken cancellationToken = default) =>
            throw new InvalidOperationException("The connection requires a bearer token.");

        public async Task<IReadOnlyList<McpToolDescriptor>> DiscoverAuthenticatedAsync(
            McpConnectionDefinition connection,
            IMcpCredentialProvider credentialProvider,
            CancellationToken cancellationToken = default)
        {
            Assert.Equal(TestToken, Assert.IsType<BearerCredential>(await credentialProvider.GetCredentialAsync(connection, cancellationToken)).Token);

            return [new McpToolDescriptor("test_tool", "Test tool", "{}")];
        }
    }

    private static HttpClient CreateOwnerClient(WebApplicationFactory<Program> factory, User owner)
    {
        var client = factory.CreateClient(new() { BaseAddress = new Uri("https://localhost"), AllowAutoRedirect = false });
        const string scheme = CookieAuthenticationDefaults.AuthenticationScheme;
        var options = factory.Services.GetRequiredService<IOptionsMonitor<CookieAuthenticationOptions>>().Get(scheme);
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, owner.Id.ToString()), new Claim(ClaimTypes.Role, owner.Role.ToString())],
            scheme));
        var cookie = options.TicketDataFormat.Protect(new AuthenticationTicket(principal, scheme));

        client.DefaultRequestHeaders.Add("Cookie", $"{options.Cookie.Name}={cookie}");

        return client;
    }
}
