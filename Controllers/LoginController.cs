using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto_MusicHUB_MVC_1.Data;
using Projeto_MusicHUB_MVC_1.Models;
using Projeto_MusicHUB_MVC_1.ViewModels;

namespace Projeto_MusicHUB_MVC_1.Controllers;

public class LoginController : Controller
{
    // _context -> É a chave do banco de dados (para buscar usuários lá dentro).
    // _passwordHasher -> É a máquina que confere se a senha digitada bate com a senha embaralhada do banco.
    private readonly AppDbContext _context;
    private readonly IPasswordHasher<Usuario> _passwordHasher;

    public LoginController(AppDbContext context, IPasswordHasher<Usuario> passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    [HttpGet]
    public IActionResult Index() => View();

    [HttpPost]
    public async Task<IActionResult> Index(LoginViewModel model) // traz o que o usuário digitou na tela (Identificador e Senha).
    {
        if (!ModelState.IsValid) return View(model);

        // 1) Tenta como usuário (e-mail, não excluído)
        var usuario = await _context.Usuario
            .FirstOrDefaultAsync(u => u.Email == model.Identificador && !u.Excluido);

        if (usuario != null)
        {
            var r = _passwordHasher.VerifyHashedPassword(usuario, usuario.SenhaHash, model.Senha);

            if (r != PasswordVerificationResult.Failed)
            {
                if (r == PasswordVerificationResult.SuccessRehashNeeded)
                {
                    if (r == PasswordVerificationResult.SuccessRehashNeeded)
                    {
                        usuario.SenhaHash = _passwordHasher.HashPassword(usuario, model.Senha);
                        await _context.SaveChangesAsync();

                        await Autenticar(usuario.IdUsuario, usuario.Nome, "Usuario");
                        return RedirectToAction("Index", "Home");
                    }
                }
            }
        }

        else
        {
            // 2) Não achou usuário: tenta como administrador (LoginAdm)
            var adm = await _context.Administrador
                .FirstOrDefaultAsync(a => a.LoginAdm == model.Identificador);

            if (adm != null)
            {
                var r = _passwordHasher.VerifyHashedPassword(new Usuario(), adm.SenhaHash, model.Senha);

                if (r != PasswordVerificationResult.Failed)
                {
                    await Autenticar(adm.IdAdministrador, adm.LoginAdm, "Administrador");
                    return RedirectToAction("Index", "Home");
                }
            }
        }

        ModelState.AddModelError("", "Login ou senha inválidos.");
        return View(model);
    }
    private async Task Autenticar(int id, string nome, string papel)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, id.ToString()),
            new Claim(ClaimTypes.Name, nome),
            new Claim(ClaimTypes.Role, papel)
        };

        var identidade = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identidade));
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Login");
    }

    [HttpGet]
    public IActionResult AcessoNegado() => View();
}