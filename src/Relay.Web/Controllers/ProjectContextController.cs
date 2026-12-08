using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Relay.Domain.Repositories;
using Relay.Domain.Services;
using Relay.Web.Authentication;

namespace Relay.Web.Controllers;

[Authorize]
[AutoValidateAntiforgeryToken]
public sealed class ProjectContextController(IApplicationContext application) : Controller
{
    [HttpPost]
    public IActionResult Select(Guid projectId, string? returnUrl)
    {
        if (application.UserId is not Guid userId ||
            HttpContext.Items[ProjectContextMiddleware.ProjectsKey] is not IReadOnlyList<ProjectSummary> projects ||
            !projects.Any(p => p.Id == projectId)) return Forbid();

        Response.Cookies.Append(ProjectContextMiddleware.CookieName(userId), projectId.ToString(),
            new CookieOptions { HttpOnly = true, Secure = true, SameSite = SameSiteMode.Lax, MaxAge = TimeSpan.FromDays(90) });
        return Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl!) : RedirectToAction("Index", "Home");
    }
}
