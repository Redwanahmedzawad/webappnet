using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MvcFun.Models;

namespace MvcFun.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Hello(string? name)
    {
        return Content($"Hi {(string.IsNullOrWhiteSpace(name) ? "there" : name)}! Running on Azure.", "text/plain");
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
