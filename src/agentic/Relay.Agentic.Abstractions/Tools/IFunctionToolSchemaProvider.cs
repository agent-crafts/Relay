namespace Relay.Agentic.Abstractions.Tools;

/// <summary>Exposes native tool input schemas without invoking tool handlers.</summary>
public interface IFunctionToolSchemaProvider
{
    /// <summary>Generates the input JSON schema for a native tool definition.</summary>
    /// <param name="definition">Native tool metadata and handler delegate.</param>
    /// <returns>The JSON schema as a string.</returns>
    string GetInputSchema(FunctionToolDefinition definition);
}
