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

    public async Task<IActionResult> Index()
    {
        var artista = await _context.Artista
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Nome == "Matuê");

        var musica = await _context.Musica
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.NomeMusica == "Artista Genérico");

        var capsula = new CapsulaViewModel
        {
            MesAtual = new ResumoMensalViewModel
            {
                Mes = "Dezembro de 2026",
                EmAnalise = true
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