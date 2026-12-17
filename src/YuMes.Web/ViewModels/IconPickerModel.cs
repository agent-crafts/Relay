using YuMes.Domain.Catalogs;

namespace YuMes.Web.ViewModels;

public sealed record IconPickerOption(string Id, string Label, string? ImagePath = null, string? SvgIcon = null);

public sealed record IconPickerModel(
    string FieldName,
    string TriggerLabel,
    string PaletteLabel,
    IReadOnlyList<IconPickerOption> Options,
    string? SelectedId,
    string FallbackIcon,
    bool CompactImages = false)
{
    public IconPickerOption? Selected => Options.FirstOrDefault(option => option.Id == SelectedId);

    public static IconPickerModel ForTeamMember(string? selected) => new(
        "Icon", "Choose member avatar", "Choose avatar",
        TeamMemberAvatars.All.Select(id => new IconPickerOption(id, id, $"~/images/avatars/{id}.svg")).ToArray(),
        selected, "users");

    public static IconPickerModel ForMcpServer(string? selected) => new(
        "icon", "Choose integration icon", "Choose icon",
        McpServerIcons.BrandOptions.Select(ToConnectorOption).ToArray(),
        McpServerIcons.IsBrand(selected) ? selected : null, McpServerIcons.Default, CompactImages: true);

    public static IconPickerOption ForMcpServerIcon(string? selected) =>
        ToConnectorOption(McpServerIcons.Options.First(icon => icon.Id == McpServerIcons.ForDisplay(selected)));

    private static IconPickerOption ToConnectorOption(McpServerIconOption icon) => icon.IsBrandIcon
        ? new(icon.Id, icon.Label, ImagePath: $"~/images/connectors/{icon.Id}.svg")
        : new(icon.Id, icon.Label, SvgIcon: icon.Id);
}
