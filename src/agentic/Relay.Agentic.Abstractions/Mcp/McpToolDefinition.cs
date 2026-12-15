using Relay.Agentic.Abstractions.Tools;

namespace Relay.Agentic.Abstractions.Mcp;

/// <summary>Identifies a remote MCP capability to resolve for an agent run. An authorization callback is required.</summary>
/// <param name="Name">Model-facing tool identifier; runtime may disambiguate collisions.</param>
/// <param name="Description">Description presented to the model.</param>
/// <param name="Endpoint">Trusted public HTTPS MCP server endpoint.</param>
/// <param name="RemoteName">Exact tool name advertised by the server.</param>
public sealed record McpToolDefinition(
    string Name,
    string Description,
    Uri Endpoint,
    string RemoteName) : ToolDefinition(Name, Description)
{
    /// <summary>Trusted host-provided secret reference; never a model argument.</summary>
    public string? CredentialReference { get; init; }

    /// <summary>Host policy evaluated against actual invocation arguments.</summary>
    public Func<IReadOnlyDictionary<string, object?>, bool>? AuthorizeArguments { get; init; }

    /// <summary>Creates the connection identity used for session isolation.</summary>
    public McpConnectionDefinition GetConnection() => new(Endpoint, CredentialReference);
}
