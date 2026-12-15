using Relay.Agentic.Tools.Resolution;
using Relay.Agentic.Abstractions.Tools;

namespace Relay.Agentic.Tools.Schema;

internal sealed class ToolSchemaProvider : IFunctionSchemaProvider
{
    public string GetInputSchema(FunctionDefinition definition) =>
        ToolFactory.Create(definition)
            .JsonSchema.GetRawText();
}
