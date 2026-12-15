using Relay.Agentic.Abstractions.Tools;

namespace Relay.Agentic.Tools;

/// <summary>Generates JSON input schemas for application function definitions.</summary>
internal sealed class FunctionSchemaProvider
    : IToolSchemaProvider<FunctionDefinition>
{
    public string GenerateInputSchema(FunctionDefinition definition) =>
        FunctionFactory.Create(definition).JsonSchema.GetRawText();
}
