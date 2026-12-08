using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Relay.Application.Tools.Queries;
using Relay.Application.Tools.Commands;
using Relay.Domain.Enums;
using Relay.Web.Authentication;

namespace Relay.Web.Controllers;

[Authorize(Policy = RelayAuthentication.OwnerPolicy)]
[Route("studio/tools")]
public sealed class ToolsController(ListToolsHandler listTools, GetToolHandler getTool, SetToolPermissionsHandler setPermissions) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken token) => View(await listTools.HandleAsync(token));

    [HttpGet("{name}")]
    public async Task<IActionResult> Profile(string name, CancellationToken token)
    {
        var tool = await getTool.HandleAsync(name, token);
        return tool is null ? NotFound() : View(tool);
    }
    [HttpPost("{name}/permissions")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Permissions(string name, [FromForm] AgentRole[] roles, CancellationToken token)
    {
        if (!ModelState.IsValid) return BadRequest();
        var result = await setPermissions.HandleAsync(name, roles ?? [], token);
        if (result == SetToolPermissionsResult.NotFound) return NotFound();
        if (result == SetToolPermissionsResult.Invalid) return BadRequest();
        if (result == SetToolPermissionsResult.Conflict) return Conflict("Permissions changed concurrently. Reload and retry.");
        TempData["ToolNotice"] = "Permissions saved.";
        return RedirectToAction(nameof(Profile), new { name });
    }
}
