using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto_MusicHUB_MVC_1.Data;
using Projeto_MusicHUB_MVC_1.ViewModels;

namespace Projeto_MusicHUB_MVC_1.Controllers;

[Authorize(Roles = "Ouvinte")]
public class CapsulaController : Controller
{
    private readonly AppDbContext _context;

    public CapsulaController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> ArtistasDaMusica(int id)
    {
        var artistas = await _context.Artista.AsNoTracking()
            .Where(a => a.IdMusica.Any(m => m.IdMusica == id))
            .OrderBy(a => a.Nome)
            .Select(a => new
            {
                id = a.IdArtista,
                nome = a.Nome,
                imagem = a.ImagemArtista
            })
            .ToListAsync();

        return Json(artistas.Select(a => new
        {
            a.id,
            a.nome,
            imagem = string.IsNullOrWhiteSpace(a.imagem)
                ? null
                : Url.Content("~/" + a.imagem.TrimStart('/')),

            url = Url.Action("Index", "Artista", new { id = a.id })
        }));
    }

    public async Task<IActionResult> Index()
    {
        var artista = await _context.Artista
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Nome == "Matuê");

        var musica = await _context.Musica
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.NomeMusica == "Artista Genérico");

        var cultura = new System.Globalization.CultureInfo("pt-BR");

        var mesAtual = DateTime.Now.ToString("MMMM", cultura);

        mesAtual = cultura.TextInfo.ToTitleCase(mesAtual);

        var capsula = new CapsulaViewModel
        {
            MesAtual = new ResumoMensalViewModel
            {
                Mes = mesAtual + DateTime.Now.ToString(" 'de' yyyy"),
                EmAnalise = false
            },

            MesAnterior = new ResumoMensalViewModel
            {
                Mes = "Novembro de 2026",
                MinutosOuvidos = 5067,

                IdArtista = artista?.IdArtista,
                ArtistaMaisOuvido = artista?.Nome ?? "Matuê",
                ArtistaImagem = artista?.ImagemArtista ?? "imgs/artistas-matuezao.png",

                IdMusica = musica?.IdMusica,
                MusicaMaisOuvidaTitulo = musica?.NomeMusica ?? "Artista Genérico",
                MusicaMaisOuvidaCapa = musica?.ImagemMusica ?? "imgs/musica_recomenda-Artista_generico.png"
            }
        };

        return View(capsula);
    }
}