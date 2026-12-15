namespace YuMes.Agentic.Abstractions.Tools;

/// <summary>Provides an application function tool definition.</summary>
public interface IFunctionProvider
{
    /// <summary>Creates the metadata and handler for a function tool.</summary>
    /// <returns>The tool definition; creating it does not invoke the handler.</returns>
    FunctionDefinition GetDefinition();
}
