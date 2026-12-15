namespace Relay.Agentic.Abstractions.Tools;

/// <summary>Exposes function tool input schemas without invoking tool handlers.</summary>
public interface IFunctionSchemaProvider
{
    /// <summary>Generates the input JSON schema for a function tool definition.</summary>
    /// <param name="definition">Function tool metadata and handler delegate.</param>
    /// <returns>The JSON schema as a string.</returns>
    string GetInputSchema(FunctionDefinition definition);
}
