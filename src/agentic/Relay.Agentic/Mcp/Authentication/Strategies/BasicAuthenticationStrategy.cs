using Relay.Agentic.Mcp.Authentication;
using System.Net.Http.Headers;
using System.Text;
using Relay.Agentic.Abstractions.Mcp.Authentication;

namespace Relay.Agentic.Mcp.Authentication.Strategies;

/// <summary>Applies Basic authentication to outgoing MCP requests.</summary>
internal sealed class BasicAuthenticationStrategy : IMcpAuthenticationStrategy
{
    public string Apply(HttpRequestMessage request, McpCredential credential)
    {
        if (credential is not BasicCredential basic ||
            !IsValidCredential(basic))
        {
            throw new UnauthorizedAccessException("MCP basic credential is unavailable or invalid.");
        }

        var encodedCredential = EncodeCredential(basic);
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", encodedCredential);
        return "Authorization";
    }

    private static bool IsValidCredential(BasicCredential credential) =>
        !string.IsNullOrWhiteSpace(credential.Username) &&
        !string.IsNullOrEmpty(credential.Password) &&
        !credential.Username.Contains(':') &&
        !credential.Username.Any(char.IsControl) &&
        !credential.Password.Any(char.IsControl);

    private static string EncodeCredential(BasicCredential credential) =>
        Convert.ToBase64String(
            Encoding.UTF8.GetBytes($"{credential.Username}:{credential.Password}"));
}
