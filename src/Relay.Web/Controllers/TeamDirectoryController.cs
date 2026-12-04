using Microsoft.AspNetCore.Authorization;
using Relay.Application.Agents.Queries;
using Microsoft.AspNetCore.Mvc;
using Relay.Application.TeamDirectory.Commands;
using Relay.Application.Departments.Commands;
using Relay.Application.TeamDirectory.Queries;
using Relay.Domain.Repositories;
using Relay.Web.Authentication;
using Relay.Web.ViewModels;

namespace Relay.Web.Controllers;

[Authorize]
[AutoValidateAntiforgeryToken]
public sealed class TeamDirectoryController(ListTeamDirectoryHandler directory, ListAgentsHandler agents) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index([FromServices] IAuthorizationService authorization,
        CancellationToken token)
    {
        var canManage = (await authorization.AuthorizeAsync(User, RelayAuthentication.OwnerPolicy)).Succeeded;
        var result = await directory.HandleAsync(token);
        return View(new TeamDirectoryPage(result, canManage));
    }

    [HttpGet]
    [Authorize(Policy = RelayAuthentication.OwnerPolicy)]
    public async Task<IActionResult> MemberForm(Guid? id, [FromServices] ListAgentsHandler agents, CancellationToken token)
    {
        var result = await directory.HandleAsync(token);
        var form = new TeamMemberForm();
        if (id is Guid memberId)
        {
            var member = result.Members.SingleOrDefault(m => m.Id == memberId);
            if (member is null) return NotFound();
            form = new TeamMemberForm { Name = member.Name, Icon = member.Icon, JobTitle = member.JobTitle,
                AgentId = member.AgentId, DepartmentId = member.DepartmentId, ReportsToId = member.ReportsToId,
                Description = member.Description, AdditionalInstructions = await directory.GetAdditionalInstructionsAsync(memberId, token) };
        }
        return View(new TeamMemberEditPage(id, form, result, await agents.HandleAsync(token)));
    }

    [HttpGet]
    public async Task<IActionResult> Data(CancellationToken token) =>
        Json(await directory.HandleAsync(token));

    [HttpGet]
    public async Task<IActionResult> Details(Guid id, CancellationToken token)
    {
        var result = await directory.HandleAsync(token);
        var member = result.Members.SingleOrDefault(m => m.Id == id);
        return member is null ? NotFound() : Json(member);
    }

    [HttpPost]
    [Authorize(Policy = RelayAuthentication.OwnerPolicy)]
    public Task<IActionResult> Create([FromForm] TeamMemberForm form,
        [FromServices] CreateTeamMemberHandler handler, CancellationToken token) =>
        SaveAsync(null, form, () => handler.HandleAsync(new(form.Name, form.Icon, form.JobTitle,
            form.AgentId, form.DepartmentId, form.ReportsToId, form.Description, form.AdditionalInstructions), token), token);

    [HttpPost]
    [Authorize(Policy = RelayAuthentication.OwnerPolicy)]
    public Task<IActionResult> Edit(Guid id, [FromForm] TeamMemberForm form,
        [FromServices] UpdateTeamMemberHandler handler, CancellationToken token) =>
        id == Guid.Empty ? Task.FromResult<IActionResult>(BadRequest()) :
            SaveAsync(id, form, () => handler.HandleAsync(new(id, form.Name, form.Icon, form.JobTitle,
                form.AgentId, form.DepartmentId, form.ReportsToId, form.Description, form.AdditionalInstructions), token), token);

    [HttpPost]
    [Authorize(Policy = RelayAuthentication.OwnerPolicy)]
    public async Task<IActionResult> Delete(Guid id,
        [FromServices] DeleteTeamMemberHandler handler, CancellationToken token) =>
        id == Guid.Empty ? BadRequest() : Result(await handler.HandleAsync(new(id), token));

    [HttpPost]
    [Authorize(Policy = RelayAuthentication.OwnerPolicy)]
    public Task<IActionResult> CreateDepartment([FromForm] DepartmentForm form,
        [FromServices] CreateDepartmentHandler handler, CancellationToken token) =>
        SaveDepartmentAsync(() => handler.HandleAsync(new(form.Name), token));

    [HttpPost]
    [Authorize(Policy = RelayAuthentication.OwnerPolicy)]
    public Task<IActionResult> EditDepartment(Guid id, [FromForm] DepartmentForm form,
        [FromServices] UpdateDepartmentHandler handler, CancellationToken token) =>
        id == Guid.Empty ? Task.FromResult<IActionResult>(BadRequest()) : SaveDepartmentAsync(() => handler.HandleAsync(new(id, form.Name), token));

    [HttpPost]
    [Authorize(Policy = RelayAuthentication.OwnerPolicy)]
    public async Task<IActionResult> DeleteDepartment(Guid id,
        [FromServices] DeleteDepartmentHandler handler, CancellationToken token) =>
        id == Guid.Empty ? BadRequest() : DepartmentResult(await handler.HandleAsync(new(id), token));

    private async Task<IActionResult> SaveDepartmentAsync(Func<Task<DepartmentSaveResult>> save)
    {
        if (!ModelState.IsValid) return DirectoryError("Enter a valid department name.");
        try { return DepartmentResult(await save()); }
        catch (ArgumentException) { return DirectoryError("Invalid department name."); }
    }

    private IActionResult DepartmentResult(DepartmentSaveResult result) => result switch
    {
        DepartmentSaveResult.Saved => RedirectToAction(nameof(Index)),
        DepartmentSaveResult.NotFound => DirectoryError("Department not found."),
        DepartmentSaveResult.HasMembers => DirectoryError("Reassign active members before deleting this department."),
        _ => DirectoryError("The department changed. Reload and try again.")
    };

    private async Task<IActionResult> SaveAsync(Guid? id, TeamMemberForm form, Func<Task<TeamMemberSaveResult>> save, CancellationToken token)
    {
        if (form.AgentId == Guid.Empty) ModelState.AddModelError(nameof(form.AgentId), "Select an agent.");
        if (form.DepartmentId == Guid.Empty) ModelState.AddModelError(nameof(form.DepartmentId), "Select a department.");
        if (!ModelState.IsValid) return await InvalidMemberFormAsync(id, form, token);
        try
        {
            var result = await save();
            if (result == TeamMemberSaveResult.Saved) return RedirectToAction(nameof(Index));
            ModelState.AddModelError(string.Empty, MemberError(result));
        }
        catch (ArgumentException) { ModelState.AddModelError(string.Empty, "Invalid team member data."); }
        return await InvalidMemberFormAsync(id, form, token);
    }

    private async Task<IActionResult> InvalidMemberFormAsync(Guid? id, TeamMemberForm form, CancellationToken token)
    {
        return View(nameof(MemberForm), new TeamMemberEditPage(id, form, await directory.HandleAsync(token), await agents.HandleAsync(token)));
    }

    private IActionResult DirectoryError(string message)
    {
        TempData["DirectoryError"] = message;
        return RedirectToAction(nameof(Index));
    }

    private IActionResult Result(TeamMemberSaveResult result) =>
        result == TeamMemberSaveResult.Saved ? RedirectToAction(nameof(Index)) : DirectoryError(MemberError(result));

    private static string MemberError(TeamMemberSaveResult result) => result switch
    {
        TeamMemberSaveResult.NotFound => "Team member not found.",
        TeamMemberSaveResult.InvalidAgent => "Select an available agent.",
        TeamMemberSaveResult.InvalidDepartment => "Select an active department.",
        TeamMemberSaveResult.InvalidReportingLine => "Select a valid reporting member.",
        TeamMemberSaveResult.HasReports => "Reassign reporting members before deleting this member.",
        _ => "The team directory changed. Reload and try again."
    };
}
