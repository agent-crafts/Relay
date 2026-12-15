using Microsoft.Extensions.AI;
using Relay.Agentic.Abstractions.Tools;

namespace Relay.Agentic.Tools.Resolution;

internal static class ToolFactory
{
    public static AIFunction Create(FunctionToolDefinition definition) =>
        AIFunctionFactory.Create(definition.Handler, name: definition.Name, description: definition.Description);
}
