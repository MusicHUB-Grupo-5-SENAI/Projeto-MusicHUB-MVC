using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Projeto_MusicHUB_MVC_1.Controllers;

[Authorize(Roles = "Ouvinte")]
public class ConfiguracoesController : Controller
{
    public IActionResult Conta()
    {
        return View();
    }

    public IActionResult Informacoes()
    {
        return View();
    }

    public IActionResult Personalizar()
    {
        return View();
    }
}