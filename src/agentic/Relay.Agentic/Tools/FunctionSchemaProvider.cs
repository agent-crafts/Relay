using Relay.Agentic.Tools.Resolution;
using Relay.Agentic.Abstractions.Tools;

namespace Relay.Agentic.Tools.Schema;

internal sealed class FunctionSchemaProvider : IToolSchemaProvider<FunctionDefinition>
{
    public string GenerateInputSchema(FunctionDefinition definition) =>
        ToolFactory.Create(definition)
            .JsonSchema.GetRawText();
}
