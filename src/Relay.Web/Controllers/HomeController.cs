using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Relay.Application.TeamDirectory.Queries;

namespace Relay.Web.Controllers;

[Authorize]
public sealed class HomeController(ListTeamDirectoryHandler directory) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken token) =>
        View(await directory.HandleAsync(token));
}
