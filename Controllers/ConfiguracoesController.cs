
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto_MusicHUB_MVC_1.Data;
using Projeto_MusicHUB_MVC_1.Models;
using Projeto_MusicHUB_MVC_1.ViewModels;

namespace Projeto_MusicHUB_MVC_1.Controllers;

[Authorize(Roles = "Ouvinte")]
public class ConfiguracoesController : Controller
{
    private readonly AppDbContext _context;
    private readonly IPasswordHasher<Usuario> _passwordHasher;
    private readonly IWebHostEnvironment _environment;

    public ConfiguracoesController(
        AppDbContext context,
        IPasswordHasher<Usuario> passwordHasher,
        IWebHostEnvironment environment)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _environment = environment;
    }

    private async Task<Usuario?> BuscarUsuarioLogado()
    {
        var idUsuario = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(idUsuario, out int id))
            return null;

        return await _context.Usuario
            .FirstOrDefaultAsync(u => u.IdUsuario == id && !u.Excluido);
    }

    // =========================================
    // CONTA
    // =========================================

    [HttpGet]
    public async Task<IActionResult> Conta()
    {
        var usuario = await BuscarUsuarioLogado();

        if (usuario == null)
            return RedirectToAction("Index", "Login");

        var model = new AlterarEmailViewModel
        {
            EmailAtual = usuario.Email
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AlterarEmail(AlterarEmailViewModel model)
    {
        var usuario = await BuscarUsuarioLogado();

        if (usuario == null)
            return RedirectToAction("Index", "Login");

        model.EmailAtual = usuario.Email;

        if (!ModelState.IsValid)
            return View("Conta", model);

        string novoEmail = model.NovoEmail.Trim();

        bool emailExiste = await _context.Usuario.AnyAsync(u =>
            u.Email == novoEmail &&
            u.IdUsuario != usuario.IdUsuario);

        if (emailExiste)
        {
            ModelState.AddModelError(
                nameof(model.NovoEmail),
                "Este e-mail já está sendo utilizado."
            );

            return View("Conta", model);
        }

        usuario.Email = novoEmail;

        await _context.SaveChangesAsync();

        TempData["SucessoEmail"] = "E-mail alterado com sucesso!";

        return RedirectToAction(nameof(Conta));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AlterarSenha(AlterarSenhaViewModel model)
    {
        var usuario = await BuscarUsuarioLogado();

        if (usuario == null)
            return RedirectToAction("Index", "Login");

        if (!ModelState.IsValid)
            return RetornarContaComErroSenha(usuario);

        var resultado = _passwordHasher.VerifyHashedPassword(
            usuario,
            usuario.SenhaHash,
            model.SenhaAtual
        );

        if (resultado == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError(
                nameof(model.SenhaAtual),
                "A senha atual está incorreta."
            );

            return RetornarContaComErroSenha(usuario);
        }

        usuario.SenhaHash = _passwordHasher.HashPassword(
            usuario,
            model.NovaSenha
        );

        await _context.SaveChangesAsync();

        TempData["SucessoSenha"] = "Senha alterada com sucesso!";

        return RedirectToAction(nameof(Conta));
    }

    private IActionResult RetornarContaComErroSenha(Usuario usuario)
    {
        var emailModel = new AlterarEmailViewModel
        {
            EmailAtual = usuario.Email
        };

        ViewData["AbrirFormularioSenha"] = true;

        return View("Conta", emailModel);
    }

    // =========================================
    // EXCLUIR CONTA
    // =========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ExcluirConta()
    {
        var usuario = await BuscarUsuarioLogado();

        if (usuario == null)
            return RedirectToAction("Index", "Login");

        usuario.Excluido = true;

        await _context.SaveChangesAsync();

        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme
        );

        return RedirectToAction("Index", "Login");
    }

    // =========================================
    // PERSONALIZAR PERFIL
    // =========================================

    [HttpGet]
    public async Task<IActionResult> Personalizar()
    {
        var usuario = await BuscarUsuarioLogado();

        if (usuario == null)
            return RedirectToAction("Index", "Login");

        ViewBag.NomeUsuario = usuario.Nome;
        ViewBag.ImagemUsuario = usuario.ImagemUsuario;

        return View();
    }

    // ALTERAR NOME

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AlterarNome(string novoNome)
    {
        var usuario = await BuscarUsuarioLogado();

        if (usuario == null)
            return RedirectToAction("Index", "Login");

        if (string.IsNullOrWhiteSpace(novoNome))
        {
            TempData["ErroPersonalizar"] = "Informe um nome válido.";
            return RedirectToAction(nameof(Personalizar));
        }

        novoNome = novoNome.Trim();

        if (novoNome.Length > 100)
        {
            TempData["ErroPersonalizar"] = "O nome deve ter no máximo 100 caracteres.";
            return RedirectToAction(nameof(Personalizar));
        }

        usuario.Nome = novoNome;

        await _context.SaveChangesAsync();

        TempData["SucessoPersonalizar"] = "Nome alterado com sucesso!";

        return RedirectToAction(nameof(Personalizar));
    }

    // ALTERAR FOTO

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AlterarFoto(IFormFile? Foto)
    {
        var usuario = await BuscarUsuarioLogado();

        if (usuario == null)
            return RedirectToAction("Index", "Login");

        if (Foto == null || Foto.Length == 0)
        {
            TempData["ErroPersonalizar"] = "Selecione uma imagem.";
            return RedirectToAction(nameof(Personalizar));
        }

        if (Foto.Length > 5 * 1024 * 1024)
        {
            TempData["ErroPersonalizar"] = "A imagem deve ter no máximo 5 MB.";
            return RedirectToAction(nameof(Personalizar));
        }

        var extensao = Path.GetExtension(Foto.FileName).ToLowerInvariant();

        string[] extensoesPermitidas =
        {
            ".jpg", ".jpeg", ".png", ".webp"
        };

        if (!extensoesPermitidas.Contains(extensao))
        {
            TempData["ErroPersonalizar"] = "Formato inválido. Utilize JPG, PNG ou WEBP.";
            return RedirectToAction(nameof(Personalizar));
        }

        string[] tiposPermitidos =
        {
            "image/jpeg",
            "image/png",
            "image/webp"
        };

        if (!tiposPermitidos.Contains(Foto.ContentType.ToLowerInvariant()))
        {
            TempData["ErroPersonalizar"] = "O arquivo enviado não é uma imagem válida.";
            return RedirectToAction(nameof(Personalizar));
        }

        var pasta = Path.Combine(
            _environment.WebRootPath,
            "imgs",
            "usuarios"
        );

        Directory.CreateDirectory(pasta);

        var nomeArquivo = Guid.NewGuid().ToString() + extensao;
        var caminho = Path.Combine(pasta, nomeArquivo);

        using (var stream = new FileStream(caminho, FileMode.Create))
        {
            await Foto.CopyToAsync(stream);
        }

        string? imagemAntiga = usuario.ImagemUsuario;

        usuario.ImagemUsuario = "/imgs/usuarios/" + nomeArquivo;

        await _context.SaveChangesAsync();

        // Remove a imagem anterior, caso ela esteja na pasta de usuários.
        if (!string.IsNullOrWhiteSpace(imagemAntiga) &&
            imagemAntiga.StartsWith(
                "/imgs/usuarios/",
                StringComparison.OrdinalIgnoreCase))
        {
            var nomeAntigo = Path.GetFileName(imagemAntiga);
            var caminhoAntigo = Path.Combine(pasta, nomeAntigo);

            if (System.IO.File.Exists(caminhoAntigo))
            {
                System.IO.File.Delete(caminhoAntigo);
            }
        }

        TempData["SucessoPersonalizar"] = "Foto de perfil alterada com sucesso!";

        return RedirectToAction(nameof(Personalizar));
    }

    // =========================================
    // OUTRAS CONFIGURAÇÕES
    // =========================================

    [HttpGet]
    public IActionResult Informacoes()
    {
        return View();
    }
}
