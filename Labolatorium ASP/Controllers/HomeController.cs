using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Labolatorium_ASP.Models;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace Labolatorium_ASP.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }
    // Część A: trasa catch-all /docs/{*path}
    public IActionResult Docs(string? path)
        => Content($"path = {path ?? "(brak)"}", "text/plain; charset=utf-8");
    // Zadanie B1: tabela tras oparta na modelu RouteInfo z zajęć
    public IActionResult Routes([FromServices] IActionDescriptorCollectionProvider provider)
    {
        var routes = provider.ActionDescriptors.Items.OfType<ControllerActionDescriptor>()
            .Select(r =>
            {
                var area = r.RouteValues.TryGetValue("Area", out var a) ? a : null;
                var conv = string.Join("/", new[] { area, r.ControllerName, r.ActionName }
                    .Where(s => !string.IsNullOrEmpty(s)));

                return new RouteInfo
                {
                    Pattern = "/" + (r.AttributeRouteInfo?.Template ?? $"{conv} (konwencjonalna)"),
                    Action = r.ActionName,
                    Controller = r.ControllerName,
                    Methods = string.Join(", ",
                        r.ActionConstraints?.OfType<HttpMethodActionConstraint>()
                            .SelectMany(c => c.HttpMethods ?? ["*"]) ?? Array.Empty<string>()),
                    Area = area
                };
            });

        return View(routes);
    }
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Boom() => throw new InvalidOperationException("Celowy wyjątek");
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
    public IActionResult HttpStatus(int code)
    {
        Response.StatusCode = code;
        ViewBag.Code = code;
        return View();
    }
}

