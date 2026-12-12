using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto_MusicHUB_MVC_1.Data;
using System.Security.Claims;

namespace Projeto_MusicHUB_MVC_1.Controllers;

[Authorize(Roles = "Ouvinte")]
public class OpcoesMusicaController : Controller
{
    private readonly AppDbContext _context;

    public OpcoesMusicaController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> BuscarMusica(int id)
    {
        var musica = await _context.Musica
            .AsNoTracking()
            .Include(m => m.IdArtista)
            .FirstOrDefaultAsync(m => m.IdMusica == id);

        if (musica == null)
        {
            return NotFound();
        }

        return Json(new
        {
            id = musica.IdMusica,
            titulo = musica.NomeMusica,
            artista = string.Join(", ",
                musica.IdArtista.Select(a => a.Nome)),
            capa = Url.Content("~/" +
                musica.ImagemMusica.TrimStart('/')),
            audio = string.IsNullOrWhiteSpace(musica.ArquivoMusica)
                ? ""
                : Url.Content("~/" +
                    musica.ArquivoMusica.TrimStart('/'))
        });
    }

    [HttpGet]
    public async Task<IActionResult> ListarPlaylists()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userId, out int idUsuario))
        {
            return Unauthorized();
        }

        var ouvinte = await _context.Ouvinte
            .FirstOrDefaultAsync(o => o.IdUsuario == idUsuario);

        if (ouvinte == null)
        {
            return NotFound();
        }

        var playlists = await _context.Playlist
            .AsNoTracking()
            .Where(p => p.IdOuvinte == ouvinte.IdOuvinte)
            .Select(p => new
            {
                id = p.IdPlaylist,
                nome = p.NomePlaylist
            })
            .ToListAsync();

        return Json(playlists);
    }
}