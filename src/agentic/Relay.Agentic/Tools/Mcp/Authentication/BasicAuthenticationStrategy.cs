using System.Net.Http.Headers;
using System.Text;
using Relay.Agentic.Abstractions.Tools.Mcp.Authentication;

namespace Relay.Agentic.Tools.Mcp.Authentication;

internal sealed class BasicAuthenticationStrategy : IMcpAuthenticationStrategy
{
    public bool Supports(McpCredential credential) => credential is BasicCredential;

    public string Apply(HttpRequestMessage request, McpCredential credential)
    {
        if (credential is not BasicCredential basic ||
            string.IsNullOrWhiteSpace(basic.Username) ||
            string.IsNullOrEmpty(basic.Password) ||
            basic.Username.Contains(':') ||
            basic.Username.Any(char.IsControl) ||
            basic.Password.Any(char.IsControl))
            throw new UnauthorizedAccessException("MCP basic credential is unavailable or invalid.");

        var encoded = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{basic.Username}:{basic.Password}"));
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", encoded);
        return "Authorization";
    }
}
