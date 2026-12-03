using Microsoft.AspNetCore.Authorization;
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
    public IActionResult Index() => View();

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
    public Task<IActionResult> Edit([FromRoute] Guid id, [FromForm] TeamMemberForm form,
        [FromServices] SaveTeamMemberHandler handler, CancellationToken token) =>
        id == Guid.Empty ? Task.FromResult<IActionResult>(BadRequest()) : SaveAsync(id, form, handler, token);

    [HttpPost]
    [Authorize(Policy = RelayAuthentication.OwnerPolicy)]
    public async Task<IActionResult> Delete([FromRoute] Guid id,
        [FromServices] DeleteTeamMemberHandler handler, CancellationToken token) =>
        id == Guid.Empty ? BadRequest() : Result(await handler.HandleAsync(new(id), token));

    [HttpPost]
    [Authorize(Policy = RelayAuthentication.OwnerPolicy)]
    public Task<IActionResult> CreateDepartment([FromForm] DepartmentForm form,
        [FromServices] SaveDepartmentHandler handler, CancellationToken token) =>
        SaveDepartmentAsync(null, form, handler, token);

    [HttpPost]
    [Authorize(Policy = RelayAuthentication.OwnerPolicy)]
    public Task<IActionResult> EditDepartment([FromRoute] Guid id, [FromForm] DepartmentForm form,
        [FromServices] SaveDepartmentHandler handler, CancellationToken token) =>
        id == Guid.Empty ? Task.FromResult<IActionResult>(BadRequest()) : SaveDepartmentAsync(id, form, handler, token);

    [HttpPost]
    [Authorize(Policy = RelayAuthentication.OwnerPolicy)]
    public async Task<IActionResult> DeleteDepartment([FromRoute] Guid id,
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
