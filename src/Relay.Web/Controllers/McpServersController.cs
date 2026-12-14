using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Relay.Application.Tools.Mcp.Commands;
using Relay.Application.Tools.Mcp.Queries;
using Relay.Web.Authentication;
using Relay.Domain.Enums;

namespace Relay.Web.Controllers;

[Authorize(Policy = RelayAuthentication.OwnerPolicy)]
[Route("studio/mcp-servers")]
public sealed class McpServersController(ListMcpServersByStatusHandler listMcpServersByStatus,
    GetMcpServerHandler getMcpServer,
    ListMcpServerToolsHandler listMcpServerTools,
    DiscoverMcpToolsHandler discoverMcpTools,
    AddMcpServerToolsHandler addMcpServerTools,
    RemoveMcpServerToolHandler removeMcpServerTool,
    ImportMcpServerHandler importMcpServer,
    SetMcpServerStatusHandler setMcpServerStatus,
    ConfigureMcpAuthenticationHandler configureAuthentication,
    RegisterMcpServerHandler registerMcpServer,
    ILogger<McpServersController> logger) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken token, bool? enabled = null)
    {
        if (!ModelState.IsValid) return BadRequest();
        ViewData["EnabledFilter"] = enabled;
        return View(await listMcpServersByStatus.HandleAsync(enabled, token));
    }

    [HttpGet("connect")]
    public IActionResult Connect() => RedirectToAction(nameof(Index));

    [HttpPost("register"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(string name, string endpoint, McpAuthenticationType authenticationType,
        string? bearerToken, DateTimeOffset? expiresAtUtc, CancellationToken token)
    {
        ViewData["Name"] = name;
        ViewData["Endpoint"] = endpoint;
        ViewData["AuthenticationType"] = authenticationType;
        try
        {
            if (ModelState.IsValid && await registerMcpServer.HandleAsync(name, endpoint, authenticationType, bearerToken, expiresAtUtc, token) is Guid id)
                return Ok(new { redirect = Url.Action(nameof(Profile), new { id, tab = "tools" }) });
        }
        catch (Exception ex) when (!token.IsCancellationRequested)
        {
            logger.LogWarning("MCP registration failed: {ErrorType}", ex.GetType().Name);
        }
        ViewData["Error"] = "Unable to register server. Check the endpoint, authentication settings and duplicate servers.";
        return PartialView("~/Views/Tools/Forms/_McpToolForm.cshtml");
    }

    [HttpPost("discover"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Discover(string name, string endpoint, CancellationToken token, bool dialog = false)
    {
        ViewData["Name"] = name;
        ViewData["Endpoint"] = endpoint;
        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(name) || name.Length > 100 || string.IsNullOrWhiteSpace(endpoint) || endpoint.Length > 2048)
            return BadRequest();
        try { var discovered = await discoverMcpTools.HandleAsync(endpoint, token); return PartialView("~/Views/Tools/Forms/_McpDiscoveryForm.cshtml", discovered); }
        catch (Exception ex) when (!token.IsCancellationRequested)
        {
            logger.LogWarning("MCP discovery failed: {ErrorType}", ex.GetType().Name);
            ViewData["Error"] = "Discovery failed. Check that the server is reachable over public HTTPS (port 443) and supports Streamable HTTP.";
            return PartialView("~/Views/Tools/Forms/_McpToolForm.cshtml");
        }
    }

    [HttpPost("import"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Import(string name, string endpoint, string[] selected, CancellationToken token, bool dialog = false, bool fromServers = false)
    {
        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(endpoint)) return BadRequest();
        try
        {
            if (await importMcpServer.HandleAsync(name, endpoint, selected ?? [], token))
                return dialog ? Ok(new { redirect = fromServers ? Url.Action(nameof(Index)) : Url.Action("Index", "Tools", new { type = "Mcp" }) }) : RedirectToAction(nameof(Index));
        }
        catch (Exception ex) when (!token.IsCancellationRequested)
        {
            logger.LogWarning("MCP import failed: {ErrorType}", ex.GetType().Name);
        }
        ViewData["Name"] = name;
        ViewData["Endpoint"] = endpoint;
        ViewData["Error"] = "Import failed. Discover again and check for duplicate servers or invalid metadata.";
        return PartialView("~/Views/Tools/Forms/_McpToolForm.cshtml");
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Profile(Guid id, CancellationToken token)
    {
        var server = await getMcpServer.HandleAsync(id, token);
        if (server is null) return NotFound();
        var catalog = await listMcpServerTools.HandleAsync(id, token);
        ViewData["RemoteTools"] = catalog.Select(row => row.RemoteTool).ToArray();
        ViewData["ToolDetails"] = catalog.Select(row => row.Detail).ToArray();
        return View(server);
    }

    [HttpPost("{id:guid}/discover-tools"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DiscoverTools(Guid id, CancellationToken token)
    {
        var server = await getMcpServer.HandleAsync(id, token);
        if (server is null) return NotFound();
        var catalog = await listMcpServerTools.HandleAsync(id, token);
        ViewData["RemoteTools"] = catalog.Select(row => row.RemoteTool).ToArray();
        ViewData["ToolDetails"] = catalog.Select(row => row.Detail).ToArray();
        ViewData["ShowDiscovery"] = true;
        try { ViewData["DiscoveredTools"] = await discoverMcpTools.HandleAsync(server.Endpoint, token); }
        catch (Exception ex) when (!token.IsCancellationRequested)
        {
            logger.LogWarning("MCP tool discovery failed: {ErrorType}", ex.GetType().Name);
            ViewData["DiscoveryError"] = "Discovery failed. Check connectivity and try again.";
        }
        return View("Profile", server);
    }

    [HttpPost("{id:guid}/add-tools"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AddTools(Guid id, string[] selected, CancellationToken token)
    {
        if (!ModelState.IsValid) return BadRequest();
        try
        {
            var imported = await addMcpServerTools.HandleAsync(id, selected ?? [], token);
            TempData["McpToolsNoticeError"] = !imported;
            TempData["McpToolsNotice"] = imported ? "Tools imported." : "Import failed. Discover again and retry.";
        }
        catch (Exception ex) when (!token.IsCancellationRequested)
        {
            logger.LogWarning("MCP tool import failed: {ErrorType}", ex.GetType().Name);
            TempData["McpToolsNoticeError"] = true;
            TempData["McpToolsNotice"] = "Import failed. Discover again and retry.";
        }
        return RedirectToAction(nameof(Profile), new { id, tab = "tools" });
    }

    [HttpPost("{id:guid}/remove-tool"), ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveTool(Guid id, Guid toolId, string confirmationName, CancellationToken token)
    {
        if (!ModelState.IsValid) return BadRequest();
        var deleted = await removeMcpServerTool.HandleAsync(id, toolId, confirmationName, token);
        TempData["McpToolsNoticeError"] = !deleted;
        TempData["McpToolsNotice"] = deleted ? "Tool deleted." : "Unable to delete tool. Check the exact name and try again.";
        return RedirectToAction(nameof(Profile), new { id, tab = "tools" });
    }

    [HttpPost("{id:guid}/status"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Status(Guid id, bool enabled, string confirmationName, CancellationToken token)
    {
        if (!ModelState.IsValid) return BadRequest();
        var server = await getMcpServer.HandleAsync(id, token);
        if (server is null) return NotFound();
        if (!string.Equals(server.Name, confirmationName, StringComparison.Ordinal)) return BadRequest();
        return await setMcpServerStatus.HandleAsync(id, enabled, token)
            ? RedirectToAction(nameof(Profile), new { id }) : BadRequest();
    }

    [HttpPost("{id:guid}/authentication"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Authentication(Guid id, McpAuthenticationType authenticationType,
        string? bearerToken, DateTimeOffset? expiresAtUtc, bool removeCredential, CancellationToken token)
    {
        if (!ModelState.IsValid) return BadRequest();
        try
        {
            var saved = await configureAuthentication.HandleAsync(id, authenticationType, bearerToken, expiresAtUtc, removeCredential, token);
            TempData["McpToolsNoticeError"] = !saved;
            TempData["McpToolsNotice"] = saved ? "Authentication updated." : "Invalid authentication settings.";
        }
        catch (Exception ex) when (!token.IsCancellationRequested)
        {
            logger.LogWarning("MCP authentication update failed: {ErrorType}", ex.GetType().Name);
            TempData["McpToolsNoticeError"] = true;
            TempData["McpToolsNotice"] = "Unable to update authentication.";
        }
        return RedirectToAction(nameof(Profile), new { id, tab = "configuration" });
    }

    [HttpPost("{id:guid}/test"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Test(Guid id, CancellationToken token)
    {
        var server = await getMcpServer.HandleAsync(id, token);
        if (server is null) return NotFound();
        try
        {
            var discovered = await discoverMcpTools.HandleAsync(server.Endpoint, token);
            TempData["McpNotice"] = $"{discovered.Count} tools discovered.";
            TempData["McpNoticeSuccess"] = true;
        }
        catch (Exception ex) when (!token.IsCancellationRequested)
        {
            logger.LogWarning("MCP connection test failed: {ErrorType}", ex.GetType().Name);
            TempData["McpNotice"] = "Check the server endpoint and connectivity, then try again.";
            TempData["McpNoticeSuccess"] = false;
        }
        return RedirectToAction(nameof(Profile), new { id });
    }
}
