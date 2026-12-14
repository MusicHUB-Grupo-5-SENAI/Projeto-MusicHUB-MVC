using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto_MusicHUB_MVC_1.Data;
using System.Security.Claims;

namespace Projeto_MusicHUB_MVC_1.Controllers;

[Authorize(Roles = "Ouvinte")]
public class NotificacaoController : Controller
{
    private readonly AppDbContext _context;

    public NotificacaoController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userId, out int idUsuario))
        {
            return Unauthorized();
        }

        var ouvinte = await _context.Ouvinte
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.IdUsuario == idUsuario);

        if (ouvinte == null)
        {
            return NotFound();
        }

        var artistasFavoritos = await _context.FavoritoArtista
            .AsNoTracking()
            .Where(f => f.IdOuvinte == ouvinte.IdOuvinte)
            .Select(f => f.IdArtista)
            .ToListAsync();

        var musicas = await _context.Musica
            .AsNoTracking()
            .Include(m => m.IdArtista)
            .Where(m => m.IdArtista.Any(a =>
                artistasFavoritos.Contains(a.IdArtista)))
            .OrderByDescending(m => m.DataLancamento)
            .ThenByDescending(m => m.IdMusica)
            .Take(4)
            .ToListAsync();

        return Json(musicas.Select(m => new
        {
            id = m.IdMusica,

            titulo = m.NomeMusica,

            artista = string.Join(", ",
                m.IdArtista.Select(a => a.Nome)),

            capa = Url.Content("~/" +
                (string.IsNullOrEmpty(m.ImagemMusica)
                    ? "imgs/musica-padrao.png"
                    : m.ImagemMusica.TrimStart('/'))),

            audio = string.IsNullOrEmpty(m.ArquivoMusica)
                ? string.Empty
                : Url.Content("~/" + m.ArquivoMusica.TrimStart('/'))
        }));
    }
}