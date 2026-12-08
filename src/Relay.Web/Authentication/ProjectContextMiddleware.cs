using Relay.Application.Projects.Queries;
using Relay.Domain.Repositories;
using Relay.Domain.Services;

namespace Relay.Web.Authentication;

public sealed class ProjectContextMiddleware(RequestDelegate next)
{
    public const string SelectedKey = "Relay.SelectedProject";
    public const string ProjectsKey = "Relay.AccessibleProjects";
    internal static string CookieName(Guid userId) => $"relay-project-{userId:N}";

    public async Task InvokeAsync(HttpContext context, IApplicationContext application,
        ListProjectsHandler all, ListAssignedProjectsHandler assigned)
    {
        if (application.UserId is Guid userId)
        {
            var projects = context.User.IsInRole("Owner")
                ? await all.HandleAsync(context.RequestAborted)
                : await assigned.HandleAsync(userId, context.RequestAborted);
            context.Items[ProjectsKey] = projects;
            var selected = Guid.TryParse(context.Request.Cookies[CookieName(userId)], out var id)
                ? projects.FirstOrDefault(p => p.Id == id) : null;
            selected ??= projects.FirstOrDefault();
            if (selected is not null) context.Items[SelectedKey] = selected.Id;
        }
        var controller = context.GetRouteValue("controller")?.ToString();
        if ((controller == "Home" || controller == "TeamDirectory") && application.ProjectId is null && context.User.Identity?.IsAuthenticated == true)
        {
            if ((context.User.IsInRole("Owner") || context.User.IsInRole("ProjectManager")) && HttpMethods.IsGet(context.Request.Method))
                context.Response.Redirect("/Projects");
            else
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return;
        }
        await next(context);
    }
}
