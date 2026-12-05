namespace Relay.Agentic.Tools;

/// <summary>A tool contract, not a permission to invoke an external system.</summary>
public interface IAgentTool
{
    string Name { get; }
    Task<ToolResult> ExecuteAsync(ToolRequest request, CancellationToken cancellationToken = default);
}

public sealed record ToolRequest(
    string RunId,
    IReadOnlyDictionary<string, string> Arguments);

public sealed record ToolResult(bool Succeeded, string Output, string? Error = null);
