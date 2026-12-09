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
        // Validação da foto
        if (model.Foto == null || model.Foto.Length == 0)
        {
            ModelState.AddModelError("Foto", "Selecione uma foto para o artista.");
        }
        else
        {
            var extensao = Path.GetExtension(model.Foto.FileName).ToLower();

            string[] extensoesPermitidas = { ".jpg", ".jpeg", ".png", ".webp" };

            if (!extensoesPermitidas.Contains(extensao))
            {
                ModelState.AddModelError("Foto", "Formato de imagem inválido. Use JPG, PNG ou WEBP.");
            }
        }

        // Validar gênero selecionado
        if (model.GeneroSelecionado.HasValue)
        {
            bool generoExiste = await _context.GeneroMusical
                .AnyAsync(g => g.IdGeneroMusical == model.GeneroSelecionado.Value);

            if (!generoExiste)
            {
                ModelState.AddModelError(
                    "GeneroSelecionado",
                    "O gênero selecionado é inválido."
                );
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

        // Salvar foto
        var pasta = Path.Combine(_environment.WebRootPath, "imgs", "artistas");
        Directory.CreateDirectory(pasta);

        var extensaoArquivo = Path.GetExtension(model.Foto!.FileName).ToLower();
        var nomeArquivo = Guid.NewGuid().ToString() + extensaoArquivo;
        var caminho = Path.Combine(pasta, nomeArquivo);

        using (var stream = new FileStream(caminho, FileMode.Create))
        {
            await model.Foto.CopyToAsync(stream);
        }

        // Criar artista
        var artista = new Artista
        {
            Nome = model.Nome,
            Nacionalidade = model.Nacionalidade,
            ImagemArtista = "/imgs/artistas/" + nomeArquivo
        };

        // Associar gênero ao artista
        var genero = await _context.GeneroMusical
            .FirstOrDefaultAsync(g => g.IdGeneroMusical == model.GeneroSelecionado);

        if (genero != null)
        {
            artista.IdGeneroMusical.Add(genero);
        }

        _context.Artista.Add(artista);
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Artista cadastrado com sucesso!";

        return RedirectToAction(nameof(Index), new { id = artista.IdArtista });
    }

}