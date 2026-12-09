namespace Relay.Agentic.Abstractions.Tools.Native;

public interface INativeToolSchemaProvider
{
    string GetInputSchema(NativeToolDefinition definition);
}
