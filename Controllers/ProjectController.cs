using Microsoft.AspNetCore.Mvc;

namespace WebApplication3.Controllers;
public class ProjectController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
