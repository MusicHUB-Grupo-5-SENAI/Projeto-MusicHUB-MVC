using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto_MusicHUB_MVC_1.Data;
using Projeto_MusicHUB_MVC_1.Models;

namespace Projeto_MusicHUB_MVC_1.Controllers;

[Authorize]
public class ArtistaController : Controller
{
    private readonly AppDbContext _context;

    public ArtistaController(AppDbContext context)
    {
        _context = context;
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
}