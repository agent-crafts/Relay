using Relay.Agentic.Tools.Resolution;
using Relay.Agentic.Abstractions.Tools;

namespace Relay.Agentic.Tools.Schema;

internal sealed class ToolSchemaProvider : IToolSchemaProvider
{
    public string GetInputSchema(ToolDefinition definition) =>
        ToolFactory.Create(definition)
            .JsonSchema.GetRawText();
}
