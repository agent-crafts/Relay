using System.Security.Claims;
using Relay.Web.Authentication;

namespace Relay.Web.ViewModels;

public sealed record AvatarViewModel(string? Name, string? PictureUrl)
{
    public static AvatarViewModel FromSession(ClaimsPrincipal user) =>
        new(user.Identity?.Name, user.FindFirstValue(RelayAuthentication.PictureClaim));
}