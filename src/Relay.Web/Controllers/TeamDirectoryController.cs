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
public sealed class TeamDirectoryController(ListTeamDirectoryHandler directory) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index([FromServices] IAuthorizationService authorization,
        [FromServices] ListAgentsHandler agents, CancellationToken token)
    {
        var canManage = (await authorization.AuthorizeAsync(User, RelayAuthentication.OwnerPolicy)).Succeeded;
        var result = await directory.HandleAsync(token);
        var choices = canManage ? await agents.HandleAsync(token) : Array.Empty<AgentSummary>();
        return View(new TeamDirectoryPage(result, choices, canManage));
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
        [FromServices] SaveTeamMemberHandler handler, CancellationToken token) =>
        SaveAsync(null, form, handler, token);

    [HttpPost]
    [Authorize(Policy = RelayAuthentication.OwnerPolicy)]
    public Task<IActionResult> Edit(Guid id, [FromForm] TeamMemberForm form,
        [FromServices] SaveTeamMemberHandler handler, CancellationToken token) =>
        id == Guid.Empty ? Task.FromResult<IActionResult>(BadRequest()) : SaveAsync(id, form, handler, token);

    [HttpPost]
    [Authorize(Policy = RelayAuthentication.OwnerPolicy)]
    public async Task<IActionResult> Delete(Guid id,
        [FromServices] DeleteTeamMemberHandler handler, CancellationToken token) =>
        id == Guid.Empty ? BadRequest() : Result(await handler.HandleAsync(new(id), token));

    [HttpPost]
    [Authorize(Policy = RelayAuthentication.OwnerPolicy)]
    public Task<IActionResult> CreateDepartment([FromForm] DepartmentForm form,
        [FromServices] SaveDepartmentHandler handler, CancellationToken token) =>
        SaveDepartmentAsync(null, form, handler, token);

    [HttpPost]
    [Authorize(Policy = RelayAuthentication.OwnerPolicy)]
    public Task<IActionResult> EditDepartment(Guid id, [FromForm] DepartmentForm form,
        [FromServices] SaveDepartmentHandler handler, CancellationToken token) =>
        id == Guid.Empty ? Task.FromResult<IActionResult>(BadRequest()) : SaveDepartmentAsync(id, form, handler, token);

    [HttpPost]
    [Authorize(Policy = RelayAuthentication.OwnerPolicy)]
    public async Task<IActionResult> DeleteDepartment(Guid id,
        [FromServices] DeleteDepartmentHandler handler, CancellationToken token) =>
        id == Guid.Empty ? BadRequest() : DepartmentResult(await handler.HandleAsync(new(id), token));

    private async Task<IActionResult> SaveDepartmentAsync(Guid? id, DepartmentForm form, SaveDepartmentHandler handler, CancellationToken token)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        try { return DepartmentResult(await handler.HandleAsync(new(id, form.Name), token)); }
        catch (ArgumentException) { return BadRequest("Invalid department name."); }
    }

    private IActionResult DepartmentResult(DepartmentSaveResult result) => result switch
    {
        DepartmentSaveResult.Saved => RedirectToAction(nameof(Index)),
        DepartmentSaveResult.NotFound => NotFound(),
        DepartmentSaveResult.HasMembers => Conflict("Reassign active members before deleting this department."),
        _ => Conflict("The department changed. Reload and try again.")
    };

    private async Task<IActionResult> SaveAsync(Guid? id, TeamMemberForm form, SaveTeamMemberHandler handler, CancellationToken token)
    {
        if (!ModelState.IsValid || form.AgentId == Guid.Empty || form.DepartmentId == Guid.Empty)
            return BadRequest(ModelState);
        try
        {
            return Result(await handler.HandleAsync(new(id, form.Name, form.Icon, form.JobTitle,
                form.AgentId, form.DepartmentId, form.ReportsToId, form.Description, form.AdditionalInstructions), token));
        }
        catch (ArgumentException) { return BadRequest("Invalid team member data."); }
    }

    private IActionResult Result(TeamMemberSaveResult result) => result switch
    {
        TeamMemberSaveResult.Saved => RedirectToAction(nameof(Index)),
        TeamMemberSaveResult.NotFound => NotFound(),
        TeamMemberSaveResult.InvalidAgent or TeamMemberSaveResult.InvalidDepartment or TeamMemberSaveResult.InvalidReportingLine => BadRequest(result.ToString()),
        TeamMemberSaveResult.HasReports => Conflict("Reassign reporting members before deleting this member."),
        _ => Conflict("The team directory changed. Reload and try again.")
    };
}
