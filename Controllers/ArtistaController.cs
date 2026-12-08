using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto_MusicHUB_MVC_1.Data;
using Projeto_MusicHUB_MVC_1.Models;

namespace Projeto_MusicHUB_MVC_1.Controllers;

public class ArtistaController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    // private readonly AppDbContext _context;

    // public ArtistaController(AppDbContext context)
    // {
    //     _context = context;
    // }

    // // * /Artista/Index/1
    // [HttpGet]
    // public async Task<IActionResult> Index(int id)
    // {
    //     // * Include -> carrega a tabela de ligação
    //     // * ThenInclude -> carrega o objeto do outro lado (Album, Musica, Genero)
    //     Artista? artista = await _context.Artista
    //         .AsNoTracking() // * só leitura, não precisa rastrear
    //         .Include(a => a.ArtistaGeneroMusical)
    //             .ThenInclude(ag => ag.IdGeneroMusicalNavigation)
    //         .Include(a => a.ArtistaAlbum)
    //             .ThenInclude(aa => aa.IdAlbumNavigation)
    //         .Include(a => a.ArtistaMusica)
    //             .ThenInclude(am => am.IdMusicaNavigation)
    //         .FirstOrDefaultAsync(a => a.IdArtista == id);

    //     if (artista == null)
    //     {
    //         return NotFound();
    //     }

    //     return View(artista);
    // }
}