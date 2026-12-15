using Relay.Agentic.Abstractions.Tools;

namespace Relay.Application.Tools.Native;

public sealed class NativeToolDefinitions(IEnumerable<IFunctionProvider> providers, IToolSchemaProvider<FunctionDefinition> schemas)
{
    public IReadOnlyList<NativeCatalogEntry> List() => providers.Select(p => p.GetDefinition())
        .Select(d => new NativeCatalogEntry(d.Name,
            System.Globalization.CultureInfo.InvariantCulture.TextInfo.ToTitleCase(d.Name.Replace('_', ' ')),
            d.Description, schemas.GenerateInputSchema(d))).OrderBy(d => d.Name, StringComparer.Ordinal).ToArray();
}
