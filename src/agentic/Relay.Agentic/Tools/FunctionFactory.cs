using Microsoft.Extensions.AI;
using Relay.Agentic.Abstractions.Tools;

namespace Relay.Agentic.Tools;

/// <summary>Creates callable AI functions from application function definitions.</summary>
internal static class FunctionFactory
{
    public static void Validate(FunctionDefinition definition) =>
        ArgumentNullException.ThrowIfNull(definition.Handler);

    public static AIFunction Create(FunctionDefinition definition)
    {
        Validate(definition);

        return AIFunctionFactory.Create(
            definition.Handler,
            name: definition.Name,
            description: definition.Description);
    }
}
