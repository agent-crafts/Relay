using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Relay.Application.Tools.Queries;
using Relay.Application.Tools.Commands;
using Relay.Application.Agents.Queries;
using Relay.Domain.Enums;
using Relay.Web.Authentication;

namespace Relay.Web.Controllers;

[Authorize(Policy = RelayAuthentication.OwnerPolicy)]
[Route("studio/tools")]
public sealed class ToolsController(ListToolsHandler listTools, GetToolHandler getTool, SetToolPermissionsHandler setPermissions, ListAgentsHandler listAgents, SetToolUserPermissionsHandler setUserPermissions) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken token) => View(await listTools.HandleAsync(token));

    [HttpGet("{name}")]
    public async Task<IActionResult> Profile(string name, CancellationToken token)
    {
        var tool = await getTool.HandleAsync(name, token);
        if (tool is null) return NotFound();
        ViewData["AvailableAgents"] = await listAgents.HandleAsync(token);
        return View(tool);
    }
    [HttpPost("{name}/permissions")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Permissions(string name, [FromForm] Guid[] agentIds, CancellationToken token)
    {
        if (!ModelState.IsValid) return BadRequest();
        var result = await setPermissions.HandleAsync(name, agentIds ?? [], token);
        if (result == SetToolPermissionsResult.NotFound) return NotFound();
        if (result == SetToolPermissionsResult.Invalid) return BadRequest();
        if (result == SetToolPermissionsResult.Conflict) return Conflict("Permissions changed concurrently. Reload and retry.");
        TempData["ToolNotice"] = "Agent assignments saved.";
        return RedirectToAction(nameof(Profile), new { name });
    }
    [HttpPost("{name}/user-permissions")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UserPermissions(string name, [FromForm] UserRole[] roles, CancellationToken token)
    {
        if (!ModelState.IsValid) return BadRequest();
        var result = await setUserPermissions.HandleAsync(name, roles ?? [], token);
        if (result == SetToolPermissionsResult.NotFound) return NotFound();
        if (result == SetToolPermissionsResult.Invalid) return BadRequest();
        if (result == SetToolPermissionsResult.Conflict) return Conflict("Permissions changed concurrently. Reload and retry.");
        TempData["ToolNotice"] = "User permissions saved.";
        return RedirectToAction(nameof(Profile), new { name });
    }
}
