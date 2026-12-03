using Microsoft.AspNetCore.Mvc;

namespace Relay.Web.Controllers;

public sealed class TeamDirectoryController : Controller
{
    public IActionResult Index() => View();
}
