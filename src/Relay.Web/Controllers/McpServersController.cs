using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Relay.Application.Tools.Mcp.Commands;
using Relay.Application.Tools.Mcp.Queries;
using Relay.Web.Authentication;
using Relay.Domain.Enums;
using Microsoft.AspNetCore.DataProtection;
using System.Text.Json;

namespace Relay.Web.Controllers;

[Authorize(Policy = RelayAuthentication.OwnerPolicy)]
[Route("studio/mcp-servers")]
public sealed class McpServersController(ListMcpServersByStatusHandler listMcpServersByStatus,
    GetMcpServerHandler getMcpServer,
    ListMcpServerToolsHandler listMcpServerTools,
    DiscoverMcpToolsHandler discoverMcpTools,
    DiscoverMcpServerToolsHandler discoverMcpServerTools,
    AddMcpServerToolsHandler addMcpServerTools,
    RemoveMcpServerToolHandler removeMcpServerTool,
    ImportMcpServerHandler importMcpServer,
    SetMcpServerStatusHandler setMcpServerStatus,
    SaveMcpBearerTokenHandler saveMcpBearerToken,
    RemoveMcpCredentialHandler removeMcpCredential,
    ConfigureMcpAnonymousHandler configureMcpAnonymous,
    IDataProtectionProvider dataProtection,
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

    private ITimeLimitedDataProtector WizardProtector => dataProtection.CreateProtector("Relay.McpRegistration.v1", User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? throw new UnauthorizedAccessException()).ToTimeLimitedDataProtector();
    private static DateTimeOffset? ToExpirationUtc(DateOnly? date) =>
        date is { } value ? new DateTimeOffset(value.ToDateTime(TimeOnly.MaxValue), TimeSpan.Zero) : null;

    private sealed record PendingConnection(string Name, string Endpoint, McpAuthenticationType AuthenticationType, string? BearerToken, DateTimeOffset? ExpiresAtUtc);

    [HttpPost("discover"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Discover(string name, string endpoint, CancellationToken token, bool dialog = false, McpAuthenticationType authenticationType = McpAuthenticationType.None, string? bearerToken = null, DateOnly? expirationDate = null)
    {
        ViewData["Name"] = name;
        ViewData["Endpoint"] = endpoint;
        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(name) || name.Length > 100 || string.IsNullOrWhiteSpace(endpoint) || endpoint.Length > 2048)
            return BadRequest();
        ViewData["AuthenticationType"] = authenticationType;
        try
        {
            var expiresAtUtc = ToExpirationUtc(expirationDate);
            var discovered = await discoverMcpTools.HandleAsync(endpoint, authenticationType, bearerToken, expiresAtUtc, token);
            ViewData["PendingConnection"] = WizardProtector.Protect(JsonSerializer.Serialize(new PendingConnection(name, endpoint, authenticationType, bearerToken, expiresAtUtc)), TimeSpan.FromMinutes(10));
            return PartialView("~/Views/Tools/Forms/_McpDiscoveryForm.cshtml", discovered);
        }
        catch (Exception ex) when (!token.IsCancellationRequested)
        {
            logger.LogWarning("MCP discovery failed: {ErrorType}", ex.GetType().Name);
            ViewData["Error"] = "Discovery failed. Check that the server is reachable over public HTTPS (port 443) and supports Streamable HTTP.";
            return PartialView("~/Views/Tools/Forms/_McpToolForm.cshtml");
        }
    }

    [HttpPost("import"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Import(string name, string endpoint, string[] selected, CancellationToken token, bool dialog = false, bool fromServers = false, string? pendingConnection = null)
    {
        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(endpoint)) return BadRequest();
        try
        {
            if (string.IsNullOrEmpty(pendingConnection)) return BadRequest();
            var pending = JsonSerializer.Deserialize<PendingConnection>(WizardProtector.Unprotect(pendingConnection));
            if (pending is null || pending.Name != name || pending.Endpoint != endpoint) return BadRequest();
            if (await importMcpServer.HandleAsync(name, endpoint, selected ?? [], token, pending.AuthenticationType, pending.BearerToken, pending.ExpiresAtUtc))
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
        try { ViewData["DiscoveredTools"] = await discoverMcpServerTools.HandleAsync(server, token); }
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
        string? bearerToken, DateOnly? expirationDate, bool removeCredential, CancellationToken token)
    {
        if (!ModelState.IsValid) return BadRequest();
        try
        {
            var result = (authenticationType, removeCredential) switch
            {
                (McpAuthenticationType.BearerToken, true) => await removeMcpCredential.HandleAsync(id, token),
                (McpAuthenticationType.BearerToken, false) => await saveMcpBearerToken.HandleAsync(id, bearerToken, ToExpirationUtc(expirationDate), token),
                (McpAuthenticationType.None, false) => await configureMcpAnonymous.HandleAsync(id, token),
                _ => McpAuthenticationResult.InvalidSettings
            };
            if (result == McpAuthenticationResult.ServerNotFound) return NotFound();
            TempData["McpToolsNoticeError"] = result != McpAuthenticationResult.Success;
            TempData["McpToolsNotice"] = result switch
            {
                McpAuthenticationResult.Success => "Authentication updated.",
                McpAuthenticationResult.ConnectionFailed => "Connection with the new credential failed. Existing authentication was not changed.",
                McpAuthenticationResult.PersistenceConflict => "Authentication could not be saved. Try again.",
                _ => "Invalid authentication settings."
            };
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
            var discovered = await discoverMcpServerTools.HandleAsync(server, token);
            TempData["McpNotice"] = $"{discovered.Count} tools discovered.";
            TempData["McpNoticeSuccess"] = true;
        }
        catch (Exception ex) when (!token.IsCancellationRequested)
        {
            logger.LogWarning("MCP connection test failed: {ErrorType}", ex.GetType().Name);
            TempData["McpNotice"] = ex is UnauthorizedAccessException
                ? "The stored credential is unavailable, expired or unauthorized. Check Authentication in Configuration."
                : "Check the server endpoint, authentication settings and connectivity, then try again.";
            TempData["McpNoticeSuccess"] = false;
        }
        return RedirectToAction(nameof(Profile), new { id });
    }
}
