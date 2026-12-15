using Relay.Agentic.Tools.Resolution;
using Relay.Agentic.Abstractions.Tools;

namespace Relay.Agentic.Tools.Schema;

internal sealed class ToolSchemaProvider : IFunctionToolSchemaProvider
{
    public string GetInputSchema(FunctionToolDefinition definition) =>
        ToolFactory.Create(definition)
            .JsonSchema.GetRawText();
}
