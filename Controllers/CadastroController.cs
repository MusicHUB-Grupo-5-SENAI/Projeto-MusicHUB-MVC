using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Projeto_MusicHUB_MVC_1.Controllers;

[Authorize(Roles = "Administrador")]
public class CadastroController : Controller
{
    [HttpGet]
    public IActionResult SelecionarCadastro()
    {
        return View();
    }
}