using Relay.Agentic;
using Relay.Application;
using Relay.Infrastructure;
using Relay.Domain.Services;
using Relay.Web.Authentication;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddApplication();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IApplicationContext, HttpApplicationContext>();
builder.Services.AddAgenticAI(options =>
{
    foreach (var endpoint in builder.Configuration.GetSection("AgenticAI:Mcp:TrustedEndpoints").GetChildren())
        options.AllowTrustedMcpEndpoint(new Uri(endpoint.Value!));
    options.UseOpenAI(
        builder.Configuration["AgenticAI:OpenAI:ApiKey"],
        builder.Configuration["AgenticAI:OpenAI:DefaultModel"]);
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