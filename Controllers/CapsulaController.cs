using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Projeto_MusicHUB_MVC_1.ViewModels;

namespace Projeto_MusicHUB_MVC_1.Controllers;

    [Authorize(Roles = "Ouvinte")]
public class CapsulaController : Controller
{   
    public IActionResult Index()
    {
        var capsula = new CapsulaViewModel
        {
            MesAtual = new ResumoMensalViewModel
            {
                Mes = "Agosto de 2026",
                EmAnalise = true
            },
            MesAnterior = new ResumoMensalViewModel
            {
                Mes = "Junho de 2026",
                MinutosOuvidos = 5067,
                ArtistaMaisOuvido = "Matuê",
                ArtistaImagem = "artistas-matuezao.png",
                MusicaMaisOuvidaTitulo = "Artista Genérico",
                MusicaMaisOuvidaCapa = "musica_recomenda-Artista_generico.png"
            }
        };
        
        return View(capsula);
    }
}