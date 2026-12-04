using Microsoft.AspNetCore.Mvc;

namespace Labolatorium_ASP.Areas.Admin.Controllers;

[Area("Admin")]
public class DashboardController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}