using Relay.Agentic.Abstractions.Tools;

namespace Relay.Agentic.Abstractions.Mcp;

/// <summary>Defines a remote MCP tool that an agent can invoke. An authorization callback is required.</summary>
/// <param name="Name">Model-facing tool identifier; runtime may disambiguate collisions.</param>
/// <param name="Description">Description of the tool's purpose.</param>
/// <param name="Connection">Trusted MCP server connection configuration.</param>
/// <param name="RemoteName">Exact tool name advertised by the remote server.</param>
public sealed record McpToolDefinition(
    string Name,
    string Description,
    McpConnectionDefinition Connection,
    string RemoteName) : ToolDefinition(Name, Description)
{
    /// <summary>Defines authorization rules for tool invocation arguments.</summary>
    public Func<IReadOnlyDictionary<string, object?>, bool>? AuthorizeArguments { get; init; }
}
