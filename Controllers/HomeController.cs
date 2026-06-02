using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MvcMimarisi.Models;

namespace MvcMimarisi.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Rentcare()
    {
        return RedirectToAction("Index", "Rentcare");
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error(string? traceId)
    {
        // GlobalExceptionMiddleware traceId query ile yonlendirir; kullaniciya destek icin referans verilir.
        var requestId = traceId ?? Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        return View(new ErrorViewModel { RequestId = requestId });
    }
}
