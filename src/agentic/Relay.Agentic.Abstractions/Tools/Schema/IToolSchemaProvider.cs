namespace Relay.Agentic.Abstractions.Tools;

public interface IToolSchemaProvider
{
    string GetInputSchema(ToolDefinition definition);
}
