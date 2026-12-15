using Relay.Agentic.Abstractions.Tools;

using Relay.Agentic.Tools;

namespace Relay.Agentic.Tools.Schema;

internal sealed class FunctionSchemaProvider : IToolSchemaProvider<FunctionDefinition>
{
    public string GenerateInputSchema(FunctionDefinition definition) =>
        FunctionFactory.Create(definition)
            .JsonSchema.GetRawText();
}
