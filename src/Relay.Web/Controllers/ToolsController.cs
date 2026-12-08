using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Relay.Application.Tools.Queries;
using Relay.Web.Authentication;

namespace Relay.Web.Controllers;

[Authorize(Policy = RelayAuthentication.OwnerPolicy)]
[Route("studio/tools")]
public sealed class ToolsController(ListToolsHandler listTools, GetToolHandler getTool) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken token) => View(await listTools.HandleAsync(token));

    [HttpGet("{name}")]
    public async Task<IActionResult> Profile(string name, CancellationToken token)
    {
        var tool = await getTool.HandleAsync(name, token);
        return tool is null ? NotFound() : View(tool);
    }
}
