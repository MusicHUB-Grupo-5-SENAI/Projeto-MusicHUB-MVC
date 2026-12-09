using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto_MusicHUB_MVC_1.Data;
using Projeto_MusicHUB_MVC_1.Models;
using Projeto_MusicHUB_MVC_1.ViewModels;

namespace Projeto_MusicHUB_MVC_1.Controllers;

[Authorize]
public class ArtistaController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public ArtistaController(AppDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    // Rota: /Artista/Index/1
    [HttpGet]
    public async Task<IActionResult> Index(int id)
    {
        Artista? artista = await _context.Artista
            .AsNoTracking()
            .Include(a => a.IdGeneroMusical)
            .Include(a => a.IdAlbum)
            .Include(a => a.IdMusica)
            .FirstOrDefaultAsync(a => a.IdArtista == id);

        if (artista == null)
        {
            return NotFound();
        }

        return View(artista);
    }

    // Rota: /Artista/Cadastrar
    [Authorize(Roles = "Administrador")]
    [HttpGet]
    public async Task<IActionResult> Cadastrar()
    {
        var model = new CadastrarArtistaViewModel
        {
            GenerosDisponiveis = await _context.GeneroMusical
                .AsNoTracking()
                .OrderBy(g => g.Nome)
                .ToListAsync()
        };

        return View(model);
    }

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    public async Task<IActionResult> Cadastrar(CadastrarArtistaViewModel model)
    {
        if (model.Foto != null)
        {
            var extensao = Path.GetExtension(model.Foto.FileName).ToLower();
            string[] extensoesPermitidas = { ".jpg", ".jpeg", ".png", ".webp" };

            if (!extensoesPermitidas.Contains(extensao))
            {
                ModelState.AddModelError("Foto", "Formato de imagem inválido. Use JPG, PNG ou WEBP.");
            }
        }

        if (!ModelState.IsValid)
        {
            model.GenerosDisponiveis = await _context.GeneroMusical
                .AsNoTracking()
                .OrderBy(g => g.Nome)
                .ToListAsync();

            return View(model);
        }

        // Salva a foto do artista em wwwroot/imgs/artistas
        var pasta = Path.Combine(_environment.WebRootPath, "imgs", "artistas");
        Directory.CreateDirectory(pasta);

        var extensaoArquivo = Path.GetExtension(model.Foto!.FileName).ToLower();
        var nomeArquivo = Guid.NewGuid().ToString() + extensaoArquivo;
        var caminho = Path.Combine(pasta, nomeArquivo);

        using (var stream = new FileStream(caminho, FileMode.Create))
        {
            await model.Foto.CopyToAsync(stream);
        }

        var artista = new Artista
        {
            Nome = model.Nome,
            Nacionalidade = model.Nacionalidade,
            // Confira em Models/Artista.cs se a coluna se chama ImagemArtista ou Foto
            ImagemArtista = "/imgs/artistas/" + nomeArquivo
        };

        if (model.GenerosSelecionados.Any())
        {
            var generos = await _context.GeneroMusical
                .Where(g => model.GenerosSelecionados.Contains(g.IdGeneroMusical))
                .ToListAsync();

            foreach (var genero in generos)
            {
                artista.IdGeneroMusical.Add(genero);
            }
        }

        _context.Artista.Add(artista);
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Artista cadastrado com sucesso!";

        return RedirectToAction(nameof(Index), new { id = artista.IdArtista });
    }
}