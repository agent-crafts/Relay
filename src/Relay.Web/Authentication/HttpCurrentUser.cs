using System.Security.Claims;
using Relay.Domain.Repositories;

namespace Relay.Web.Authentication;

internal sealed class HttpApplicationContext(IHttpContextAccessor accessor) : IApplicationContext
{
    public Guid? UserId => accessor.HttpContext?.User is { Identity.IsAuthenticated: true } principal
        && Guid.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;
}
