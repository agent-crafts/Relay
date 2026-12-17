using YuMes.Domain.Entities;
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

    [Fact]
    public void Member_palette_preserves_avatar_ids_and_unselected_state()
    {
        var picker = IconPickerModel.ForTeamMember("avatar-02");
        Assert.Equal(TeamMemberAvatars.All, picker.Options.Select(option => option.Id));
        Assert.Equal("~/images/avatars/avatar-02.svg", picker.Selected?.ImagePath);
        Assert.Null(IconPickerModel.ForTeamMember(null).Selected);
    }
}
