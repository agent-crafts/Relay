namespace Relay.Agentic.Abstractions.Tools;

/// <summary>Describes a native application function that an agent can invoke.</summary>
/// <param name="Name">Model-facing tool identifier.</param>
/// <param name="Description">Description of the tool's purpose.</param>
/// <param name="Handler">Delegate implementing the tool; its signature supplies the input schema.</param>
public sealed record FunctionToolDefinition(string Name, string Description, Delegate Handler)
    : ToolDefinition(Name, Description);
