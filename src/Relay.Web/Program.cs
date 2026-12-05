using Microsoft.Extensions.AI;
using OpenAI;
using Relay.Agentic;
using Relay.Application;
using Relay.Infrastructure;
using Relay.Web.Authentication;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddApplication();
builder.Services.AddRelayAgenticWithModelSelection();

builder.Services.AddSingleton<Func<string, IChatClient>>(_ => model =>
{
    var key = builder.Configuration["OPENAI_API_KEY"];
    if (string.IsNullOrWhiteSpace(key))
        throw new InvalidOperationException("OpenAI API key is not configured.");

    return new OpenAIClient(key).GetChatClient(model).AsIChatClient();
});

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddRelayAuthentication(builder.Configuration);

var app = builder.Build();
app.UseHttpsRedirection();
app.UseStatusCodePagesWithReExecute("/account/http-status/{0}");
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapStaticAssets();
app.MapControllerRoute("hq", "hq", new { controller = "Home", action = "Index" });
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}")
    .RequireAuthorization();
app.Run();

public partial class Program { }