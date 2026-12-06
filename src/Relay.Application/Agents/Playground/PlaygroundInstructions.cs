namespace Relay.Application.Agents.Playground;

internal static class PlaygroundInstructions
{
    private const string PresentationInstructions = "\n\nPlayground presentation formats: use fenced mermaid for diagrams, math for LaTeX, chart for JSON with type (bar or line), labels and values arrays, and ui for JSON with title and fields (each with label and type: text, email, password or checkbox). Use these only when useful. UI previews are local and do not execute actions.";

    internal static string Compose(string agentInstructions)
    {
        return agentInstructions + PresentationInstructions;
    }
}
