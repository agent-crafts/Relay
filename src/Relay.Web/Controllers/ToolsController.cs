using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Relay.Application.Tools.Queries;
using Relay.Web.Authentication;

namespace Relay.Web.Controllers;

[Authorize(Policy = RelayAuthentication.OwnerPolicy)]
[Route("studio/tools")]
public sealed class ToolsController(ListToolsHandler listTools) : Controller
{
    [HttpGet]
    public IActionResult Index() => View(listTools.Handle());

    [HttpGet("{name}")]
    public IActionResult Profile(string name)
    {
        var tool = listTools.Handle().SingleOrDefault(tool => string.Equals(tool.Name, name, StringComparison.Ordinal));
        return tool is null ? NotFound() : View(tool);
    }
}
