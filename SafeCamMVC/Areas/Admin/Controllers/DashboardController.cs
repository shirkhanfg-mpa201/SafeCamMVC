using Microsoft.AspNetCore.Mvc;

namespace SafeCamMVC.Areas.Admin.Controllers;

[Area("Admin")]

public class DashboardController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
