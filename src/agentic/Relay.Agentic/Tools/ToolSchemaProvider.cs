using Relay.Agentic.Abstractions.Tools;

namespace Relay.Agentic.Tools;

internal sealed class ToolSchemaProvider : IToolSchemaProvider
{
    public string GetInputSchema(ToolDefinition definition) =>
        ToolFactory.Create(definition as DelegateToolDefinition ?? throw new ArgumentException("A delegate-backed tool definition is required.", nameof(definition)))
            .JsonSchema.GetRawText();
}
