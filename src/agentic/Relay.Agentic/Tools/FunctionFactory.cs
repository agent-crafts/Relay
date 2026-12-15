using Microsoft.Extensions.AI;
using Relay.Agentic.Abstractions.Tools;

namespace Relay.Agentic.Tools;

/// <summary>Creates callable AI functions from application function definitions.</summary>
internal sealed class FunctionFactory : IToolFactory
{
    public bool CanCreate(ToolDefinition definition) => definition is FunctionDefinition;

    void IToolFactory.Validate(ToolDefinition definition, HashSet<string> names)
    {
        var function = (FunctionDefinition)definition;
        if (!names.Add(function.Name))
            throw new ArgumentException("Duplicate tool name.", "definitions");

        Validate(function);
    }

    public Task<AIFunction> CreateAsync(
        ToolDefinition definition,
        HashSet<string> names,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var function = Create((FunctionDefinition)definition);
        if (definition.Authorize is { } authorize)
            function = new FunctionAccessGuard(function, authorize);

        return Task.FromResult(function);
    }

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
