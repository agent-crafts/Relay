using System.Security.Claims;
using Relay.Domain.Services;

namespace Relay.Web.Authentication;

internal sealed class HttpApplicationContext(IHttpContextAccessor accessor) : IApplicationContext
{
    public Guid? ProjectId => accessor.HttpContext?.Items[ProjectContextMiddleware.SelectedKey] is Guid id ? id : null;

    public Guid? UserId => accessor.HttpContext?.User is { Identity.IsAuthenticated: true } principal
        && Guid.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;
}
