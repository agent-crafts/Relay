using Relay.Agentic.Abstractions.Tools.Native;

namespace Relay.Agentic.Tools.Native;

internal sealed class NativeToolSchemaProvider : INativeToolSchemaProvider
{
    public string GetInputSchema(NativeToolDefinition definition) =>
        NativeToolFactory.Create(definition)
            .JsonSchema.GetRawText();
}
