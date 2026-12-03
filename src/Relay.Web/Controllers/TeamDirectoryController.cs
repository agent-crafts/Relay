using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Relay.Web.Controllers;

[Authorize]
public sealed class TeamDirectoryController : Controller
{
    [HttpGet]
    public IActionResult Index() => View();
}
