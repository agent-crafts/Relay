using Relay.Agentic.Abstractions.Tools;
using Relay.Domain.Entities;
using Relay.Domain.Enums;
using Relay.Domain.Extensions;
using Relay.Domain.Repositories;

namespace Relay.Application.Tools.Native.Queries;

public sealed class DiscoverNativeToolsHandler(NativeToolDefinitions definitions, IToolRepository tools)
{
    public async Task<IReadOnlyList<NativeCatalogEntry>> HandleAsync(CancellationToken token)
    {
        var available = new List<NativeCatalogEntry>();
        foreach (var definition in definitions.List())
        {
            var existing = await tools.GetNativeByNameIncludingDeletedAsync(definition.Name, token);
            if (existing is null || (existing.Type == ToolType.Native && existing.DeletedAtUtc is not null))
                available.Add(definition);
        }
        return available;
    }
}
