namespace Relay.Agentic.Abstractions.Tools;

/// <summary>Provides an application function tool definition.</summary>
public interface IFunctionToolProvider
{
    /// <summary>Creates the metadata and handler for a function tool.</summary>
    /// <returns>The tool definition; creating it does not invoke the handler.</returns>
    FunctionToolDefinition GetDefinition();
}
