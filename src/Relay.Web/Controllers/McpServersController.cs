using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Relay.Application.Tools.Mcp;
using Relay.Web.Authentication;

namespace Relay.Web.Controllers;

[Authorize(Policy = RelayAuthentication.OwnerPolicy)]
[Route("studio/mcp-servers")]
public sealed class McpServersController(McpCatalogHandler catalog, ILogger<McpServersController> logger) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken token) => View(await catalog.ListAsync(token));

    [HttpGet("connect")]
    public IActionResult Connect() => View();

    [HttpPost("discover"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Discover(string name, string endpoint, CancellationToken token)
    {
        ViewData["Name"] = name;
        ViewData["Endpoint"] = endpoint;
        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(name) || name.Length > 100 || string.IsNullOrWhiteSpace(endpoint) || endpoint.Length > 2048)
            return BadRequest();
        try { return View("Connect", await catalog.DiscoverAsync(endpoint, token)); }
        catch (Exception ex) when (!token.IsCancellationRequested)
        {
            logger.LogWarning("MCP discovery failed: {ErrorType}", ex.GetType().Name);
            ViewData["Error"] = "Discovery failed. Check the configured trusted endpoint and server availability.";
            return View("Connect");
        }
    }

    [HttpPost("import"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Import(string name, string endpoint, string[] selected, CancellationToken token)
    {
        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(endpoint)) return BadRequest();
        try
        {
            if (await catalog.ImportAsync(name, endpoint, selected ?? [], token))
                return RedirectToAction(nameof(Index));
        }
        catch (Exception ex) when (!token.IsCancellationRequested)
        {
            logger.LogWarning("MCP import failed: {ErrorType}", ex.GetType().Name);
        }
        ViewData["Name"] = name;
        ViewData["Endpoint"] = endpoint;
        ViewData["Error"] = "Import failed. Discover again and check for duplicate servers or invalid metadata.";
        return View("Connect");
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Profile(Guid id, CancellationToken token)
    {
        var server = await catalog.GetAsync(id, token);
        if (server is null) return NotFound();
        ViewData["RemoteTools"] = await catalog.ListToolsAsync(id, token);
        return View(server);
    }

    [HttpPost("{id:guid}/status"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Status(Guid id, bool enabled, CancellationToken token) =>
        ModelState.IsValid && await catalog.SetEnabledAsync(id, enabled, token)
            ? RedirectToAction(nameof(Profile), new { id }) : BadRequest();

    [HttpPost("{id:guid}/test"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Test(Guid id, CancellationToken token)
    {
        var server = await catalog.GetAsync(id, token);
        if (server is null) return NotFound();
        try { TempData["McpNotice"] = $"Connection succeeded. {(await catalog.DiscoverAsync(server.Endpoint, token)).Count} tools discovered."; }
        catch (Exception ex) when (!token.IsCancellationRequested)
        {
            logger.LogWarning("MCP connection test failed: {ErrorType}", ex.GetType().Name);
            TempData["McpNotice"] = "Connection test failed.";
        }
        return RedirectToAction(nameof(Profile), new { id });
    }
}
