using Microsoft.AspNetCore.Mvc;

namespace Projeto_MusicHUB_MVC_1.Controllers;

public class PlaylistController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}