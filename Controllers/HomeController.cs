using Microsoft.AspNetCore.Mvc;
using MyProfile_site.Models;
using System.Diagnostics;

namespace MyProfile_site.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index() => View(); // Home page
    public IActionResult Skills() => View();
    public IActionResult Projects() => View();
    public IActionResult AboutMe() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
