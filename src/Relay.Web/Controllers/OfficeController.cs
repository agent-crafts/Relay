using Microsoft.AspNetCore.Mvc;

namespace Relay.Web.Controllers;

public sealed class OfficeController : Controller
{
    public IActionResult Index() => View();
}