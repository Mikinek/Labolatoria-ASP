using Microsoft.AspNetCore.Mvc;

namespace Labolatorium_ASP.Areas.Admin.Controllers;

[Area("Admin")]
public class AuthorsController : Controller
{
    private static readonly List<string> _authors = new()
    {
        "Stanisław Lem",
        "Bolesław Prus",
        "Andrzej Sapkowski"
    };

    [HttpGet]
    public IActionResult Index() => View(_authors);

    [HttpPost]
    public IActionResult Create(string name)
    {
        if (!string.IsNullOrWhiteSpace(name))
        {
            _authors.Add(name.Trim());
        }
        return RedirectToAction(nameof(Index));
    }
}