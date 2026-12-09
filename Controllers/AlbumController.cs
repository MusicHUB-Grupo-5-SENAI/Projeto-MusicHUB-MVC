using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto_MusicHUB_MVC_1.Data;
using Projeto_MusicHUB_MVC_1.Models;

namespace Projeto_MusicHUB_MVC_1.Controllers;

[Authorize]
public class AlbumController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}