namespace Relay.Agentic.Abstractions.Tools;

/// <summary>Provides a native application tool definition.</summary>
public interface IToolDefinitionProvider
{
    /// <summary>Creates the metadata and handler for a native tool.</summary>
    /// <returns>The tool definition; creating it does not invoke the handler.</returns>
    ToolDefinition GetDefinition();
}
