using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Relay.Application.Departments.Commands;
using Relay.Application.Departments.Queries;
using Relay.Domain.Repositories;
using Relay.Web.Authentication;
using Relay.Web.ViewModels;

namespace Relay.Web.Controllers;

[Authorize(Policy = RelayAuthentication.OwnerPolicy)]
[AutoValidateAntiforgeryToken]
public sealed class DepartmentsController(ListDepartmentsHandler departments) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken token) =>
        View(await departments.HandleAsync(token));

    [HttpPost]
    public Task<IActionResult> Create([FromForm] DepartmentForm form,
        [FromServices] CreateDepartmentHandler handler, CancellationToken token) =>
        SaveDepartmentAsync(() => handler.HandleAsync(new(form.Name), token));

    [HttpPost]
    public Task<IActionResult> Edit(Guid id, [FromForm] DepartmentForm form,
        [FromServices] UpdateDepartmentHandler handler, CancellationToken token) =>
        id == Guid.Empty ? Task.FromResult<IActionResult>(BadRequest()) : SaveDepartmentAsync(() => handler.HandleAsync(new(id, form.Name), token));

    [HttpPost]
    public async Task<IActionResult> Delete(Guid id,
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

    private IActionResult DirectoryError(string message)
    {
        TempData["DepartmentError"] = message;
        return RedirectToAction(nameof(Index));
    }
}
