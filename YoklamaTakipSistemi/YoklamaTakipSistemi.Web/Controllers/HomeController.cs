using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YoklamaTakipSistemi.Web.Models;

namespace YoklamaTakipSistemi.Web.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        // Eğer kullanıcı giriş yapmamışsa Login sayfasına yönlendir
        if (!User.Identity?.IsAuthenticated ?? true)
        {
            return RedirectToAction("Login", "Account");
        }

        // Giriş yapmış kullanıcıyı role göre yönlendir
        if (User.IsInRole("Admin"))
        {
            return RedirectToAction("Index", "Admin");
        }
        else if (User.IsInRole("Dekan"))
        {
            return RedirectToAction("Index", "Dekan");
        }
        else if (User.IsInRole("BolumBaskani"))
        {
            return RedirectToAction("Index", "BolumBaskani");
        }
        else if (User.IsInRole("Ogretmen"))
        {
            return RedirectToAction("Index", "Ogretmen");
        }
        else if (User.IsInRole("Ogrenci"))
        {
            return RedirectToAction("Index", "Ogrenci");
        }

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
