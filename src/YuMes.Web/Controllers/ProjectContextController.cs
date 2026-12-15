using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YuMes.Domain.Repositories;
using YuMes.Domain.Services;
using YuMes.Web.Authentication;

namespace YuMes.Web.Controllers;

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
