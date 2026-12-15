using Microsoft.Extensions.AI;
using Relay.Agentic.Abstractions.Tools;

namespace Relay.Agentic.Tools;

/// <summary>Creates callable AI functions from application function definitions.</summary>
internal static class FunctionFactory
{
    public static AIFunction Create(FunctionDefinition definition) =>
        AIFunctionFactory.Create(
            definition.Handler,
            name: definition.Name,
            description: definition.Description);
}
