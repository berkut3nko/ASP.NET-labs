using Microsoft.AspNetCore.Mvc;

namespace MvcLab.Controllers;

public class LabController : Controller
{
    [HttpGet("/info")]
    public IActionResult Info()
    {
        // Pass data to the view using ViewBag
        ViewBag.LabNumber = "1";
        ViewBag.Theme = "Вступ до ASP.NET Core";
        ViewBag.Goal = "Ознайомитися з основними принципами роботи .NET...";
        ViewBag.StudentName = "Іван Іванов";

        return View();
    }
}