using Microsoft.Extensions.AI;
using Relay.Agentic.Abstractions.Tools.Native;

namespace Relay.Agentic.Tools.Native;

internal static class NativeToolFactory
{
    public static AIFunction Create(NativeToolDefinition definition) =>
        AIFunctionFactory.Create(definition.Handler, name: definition.Name, description: definition.Description);
}
