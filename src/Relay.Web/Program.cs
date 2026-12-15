using Mediator;
using Relay.Agentic;
using Relay.Application;
using Relay.Application.Tools.Mcp.Queries;
using Relay.Infrastructure;
using Relay.Domain.Services;
using Relay.Web.Authentication;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddApplication();
builder.Services.AddMediator(options =>
{
    options.ServiceLifetime = ServiceLifetime.Scoped;
    options.Assemblies = [typeof(ListMcpServersByStatusQuery)];
});
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IApplicationContext, HttpApplicationContext>();
builder.Services.AddScoped<McpRegistrationTicketProtector>();
builder.Services.AddAgenticAI(options =>
{
    options.UseOpenAI(
        builder.Configuration["AgenticAI:OpenAI:ApiKey"],
        builder.Configuration["AgenticAI:OpenAI:DefaultModel"]);

    options.UseRunTimeout(TimeSpan.FromMinutes(2));

    options.UseExecutionBudget(budget => budget.MaxToolInvocations = 10);
});

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddRelayAuthentication(builder.Configuration);

var app = builder.Build();
app.UseHttpsRedirection();
app.UseStatusCodePagesWithReExecute("/account/http-status/{0}");
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<ProjectContextMiddleware>();
app.MapStaticAssets();
app.MapControllerRoute("hq", "hq", new { controller = "Home", action = "Index" });
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}")
    .RequireAuthorization();
app.Run();

public partial class Program { }