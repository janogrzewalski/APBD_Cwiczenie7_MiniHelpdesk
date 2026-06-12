using Microsoft.AspNetCore.Mvc;

namespace MiniHelpdesk.Controllers;

public class ErrorController : Controller
{
    [Route("Error")]
    public IActionResult Index()
    {
        return View("~/Views/Shared/Error.cshtml");
    }
}