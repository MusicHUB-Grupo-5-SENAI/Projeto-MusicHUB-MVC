using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Projeto_MusicHUB_MVC_1.Models;

namespace Projeto_MusicHUB_MVC_1.Controllers;

public class ArtistaController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
