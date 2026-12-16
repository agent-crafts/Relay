using Microsoft.Extensions.AI;

namespace YuMes.Agentic.Tools;

/// <summary>Creates tools of a supported definition type within an agent run.</summary>
internal interface IToolFactory
{
    bool CanCreate(ToolDefinition definition);
    void Validate(ToolDefinition definition, HashSet<string> names);
    Task<AIFunction> CreateAsync(
        ToolDefinition definition,
        HashSet<string> names,
        CancellationToken cancellationToken);
}
