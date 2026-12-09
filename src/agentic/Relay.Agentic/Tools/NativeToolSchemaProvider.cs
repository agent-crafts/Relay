using Microsoft.Extensions.AI;
using Relay.Agentic.Abstractions.Tools.Native;

namespace Relay.Agentic.Tools;

internal sealed class NativeToolSchemaProvider : INativeToolSchemaProvider
{
    public string GetInputSchema(NativeToolDefinition definition) =>
        AIFunctionFactory.Create(definition.Handler, name: definition.Name, description: definition.Description)
            .JsonSchema.GetRawText();
}
