using YuMes.Domain.Catalogs;
using YuMes.Web.ViewModels;

namespace YuMes.IntegrationTests.Web;

public sealed class IconPickerModelTests
{
    [Fact]
    public void Connector_palette_uses_the_domain_catalog_and_a_safe_default()
    {
        var picker = IconPickerModel.ForMcpServer("server-cog");
        Assert.Equal(McpServerIcons.All, picker.Options.Select(option => option.Id));
        Assert.Equal("server-cog", picker.Selected?.SvgIcon);
        Assert.Equal("Server", picker.Selected?.Label);
        Assert.Equal(McpServerIcons.Default, IconPickerModel.ForMcpServer("unknown").Selected?.Id);
    }

    [Theory]
    [InlineData("github", "GitHub")]
    [InlineData("jira", "Jira")]
    [InlineData("googledrive", "Google Drive")]
    public void Brand_icons_use_the_same_local_asset_in_the_palette_and_server_views(string id, string label)
    {
        var option = IconPickerModel.ForMcpServerIcon(id);
        Assert.True(McpServerIcons.IsValid(id));
        Assert.Equal(label, option.Label);
        Assert.Equal($"~/images/connectors/{id}.svg", option.ImagePath);
        Assert.Null(option.SvgIcon);
        Assert.Equal(option, IconPickerModel.ForMcpServer(id).Selected);
    }

    [Fact]
    public void Connector_catalog_preserves_unique_storage_safe_ids_and_generic_fallback()
    {
        Assert.Equal(McpServerIcons.All.Count, McpServerIcons.All.Distinct(StringComparer.Ordinal).Count());
        Assert.All(McpServerIcons.All, id => Assert.InRange(id.Length, 1, McpServerIcons.MaxLength));
        Assert.Equal(McpServerIcons.Default, IconPickerModel.ForMcpServerIcon("../untrusted").SvgIcon);
        Assert.Null(IconPickerModel.ForMcpServerIcon(null).ImagePath);
    }

    [Fact]
    public void Member_palette_preserves_avatar_ids_and_unselected_state()
    {
        var picker = IconPickerModel.ForTeamMember("avatar-02");
        Assert.Equal(TeamMemberAvatars.All, picker.Options.Select(option => option.Id));
        Assert.Equal("~/images/avatars/avatar-02.svg", picker.Selected?.ImagePath);
        Assert.Null(IconPickerModel.ForTeamMember(null).Selected);
    }
}
