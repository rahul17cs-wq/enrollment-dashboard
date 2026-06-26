using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using EnrollmentSystem.Models;

namespace EnrollmentSystem.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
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
    [Route("Home/StatusCode/{code:int}")]
    public IActionResult StatusCode(int code)
    {
        if (code == 404)
        {
            ViewData["Message"] = "The enrollment record you're looking for doesn't exist.";
        }
        return View("StatusCode");
    }
}
