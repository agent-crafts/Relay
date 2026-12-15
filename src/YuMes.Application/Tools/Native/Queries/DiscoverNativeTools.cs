using YuMes.Agentic.Abstractions.Tools;
using YuMes.Domain.Entities;
using YuMes.Domain.Enums;
using YuMes.Domain.Extensions;
using YuMes.Domain.Repositories;

namespace YuMes.Application.Tools.Native.Queries;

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
