using Relay.Agentic.Abstractions.Tools.Native;
using Relay.Domain.Entities;
using Relay.Domain.Enums;
using Relay.Domain.Extensions;
using Relay.Domain.Repositories;

namespace Relay.Application.Tools.Native;

public sealed record NativeCatalogEntry(string Name, string DisplayName, string Description, string InputSchema);

public sealed class NativeCatalogHandler(IEnumerable<INativeToolDefinition> providers,
    INativeToolSchemaProvider schemas, IToolRepository tools, IUnitOfWork work)
{
    private IReadOnlyList<NativeCatalogEntry> Definitions() => providers.Select(p => p.GetDefinition())
        .Select(d => new NativeCatalogEntry(d.Name,
            System.Globalization.CultureInfo.InvariantCulture.TextInfo.ToTitleCase(d.Name.Replace('_', ' ')),
            d.Description, schemas.GetInputSchema(d))).OrderBy(d => d.Name, StringComparer.Ordinal).ToArray();

    public async Task<IReadOnlyList<NativeCatalogEntry>> DiscoverAsync(CancellationToken token)
    {
        var available = new List<NativeCatalogEntry>();
        foreach (var definition in Definitions())
        {
            var existing = await tools.GetNativeByNameIncludingDeletedAsync(definition.Name, token);
            if (existing is null || (existing.Type == ToolType.Native && existing.DeletedAtUtc is not null))
                available.Add(definition);
        }
        return available;
    }

    public async Task<bool> RegisterAsync(string[] selected, CancellationToken token)
    {
        if (selected.Length is 0 or > 100 || selected.Distinct(StringComparer.OrdinalIgnoreCase).Count() != selected.Length)
            return false;
        var definitions = Definitions();
        var entries = new List<Tool>();
        foreach (var name in selected)
        {
            var matches = definitions.Where(d => string.Equals(d.Name, name, StringComparison.Ordinal)).ToArray();
            if (matches.Length != 1) return false;
            var d = matches[0];
            entries.Add(Tool.Create(d.Name, d.DisplayName, d.Description, ToolType.Native, d.InputSchema));
        }
        return await work.ExecuteAsync(async ct =>
        {
            var registrations = new List<(Tool Entry, Tool? Existing)>();
            foreach (var entry in entries)
            {
                var existing = await tools.GetNativeByNameIncludingDeletedAsync(entry.Name, ct);
                if (existing is not null && (existing.Type != ToolType.Native || existing.DeletedAtUtc is null))
                    return false;
                registrations.Add((entry, existing));
            }
            foreach (var (entry, existing) in registrations)
            {
                if (existing is null) tools.Add(entry);
                else existing.RestoreNativeRegistration(entry.DisplayName, entry.Description, entry.InputSchema!);
            }
            return true;
        }, true, _ => false, token);
    }
}
