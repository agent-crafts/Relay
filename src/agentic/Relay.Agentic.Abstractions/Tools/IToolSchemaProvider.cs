namespace Relay.Agentic.Abstractions.Tools;

/// <summary>Generates tool input schemas without invoking tool handlers.</summary>
/// <typeparam name="TDefinition">The supported tool definition type.</typeparam>
public interface IToolSchemaProvider<in TDefinition> where TDefinition : ToolDefinition
{
    /// <summary>Generates the input JSON schema for the supplied tool definition.</summary>
    /// <param name="definition">The tool definition.</param>
    /// <returns>The JSON schema as a string.</returns>
    string GenerateInputSchema(TDefinition definition);
}
