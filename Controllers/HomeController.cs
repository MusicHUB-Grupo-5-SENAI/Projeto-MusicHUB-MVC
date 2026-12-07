using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Projeto_MusicHUB_MVC_1.Models;

namespace Projeto_MusicHUB_MVC_1.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Explore()
    {
        return View();
    }
    public IActionResult Favorito()
    {
        return View();
    }
}
