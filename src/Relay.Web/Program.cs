using Relay.Application;
using Relay.Infrastructure;
using Relay.Web.Authentication;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddRelayAuthentication(builder.Configuration);

var app = builder.Build();
app.UseHttpsRedirection();
app.UseStatusCodePagesWithReExecute("/account/http-status/{0}");
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapStaticAssets();
app.MapControllerRoute("hq", "hq", new { controller = "Office", action = "Index" });
app.MapControllerRoute("default", "{controller=Office}/{action=Index}/{id?}")
    .RequireAuthorization();
app.Run();

public partial class Program { }