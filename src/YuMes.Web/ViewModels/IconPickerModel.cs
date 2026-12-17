using YuMes.Domain.Catalogs;

namespace YuMes.Web.ViewModels;

public sealed record IconPickerOption(string Id, string Label, string? ImagePath = null, string? SvgIcon = null);

public sealed record IconPickerModel(
    string FieldName,
    string TriggerLabel,
    string PaletteLabel,
    IReadOnlyList<IconPickerOption> Options,
    string? SelectedId,
    string FallbackIcon)
{
    public IconPickerOption? Selected => Options.FirstOrDefault(option => option.Id == SelectedId);

    public static IconPickerModel ForTeamMember(string? selected) => new(
        "Icon", "Choose member avatar", "Choose avatar",
        TeamMemberAvatars.All.Select(id => new IconPickerOption(id, id, $"~/images/avatars/{id}.svg")).ToArray(),
        selected, "users");

    public static IconPickerModel ForMcpServer(string? selected) => new(
        "icon", "Choose server icon", "Choose icon",
        McpServerIcons.Options.Select(icon => new IconPickerOption(icon.Id, icon.Label, SvgIcon: icon.Id)).ToArray(),
        McpServerIcons.ForDisplay(selected), McpServerIcons.Default);
}
