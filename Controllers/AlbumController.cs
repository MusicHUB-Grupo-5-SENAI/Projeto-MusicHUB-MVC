using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto_MusicHUB_MVC_1.Data;
using Projeto_MusicHUB_MVC_1.Helpers;
using Projeto_MusicHUB_MVC_1.Models;
using Projeto_MusicHUB_MVC_1.ViewModels;

namespace Projeto_MusicHUB_MVC_1.Controllers;

[Authorize]
public class AlbumController : Controller
{
    private readonly AppDbContext _context;

    public AlbumController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int? id)
    {
        var query = _context.Album
            .AsNoTracking()
            .Include(a => a.IdArtista)
            .Include(a => a.Musica)
                .ThenInclude(m => m.IdArtista)
            .AsQueryable();

        var album = id.HasValue
            ? await query.FirstOrDefaultAsync(a => a.IdAlbum == id.Value)
            : await query.FirstOrDefaultAsync();

        if (album == null)
            return NotFound();

        var faixasOrdenadas = album.Musica
            .OrderBy(m => m.IdMusica)
            .ToList();

        var totalSegundos = faixasOrdenadas.Sum(m => m.DuracaoSegundos);

        var idsArtistasDoAlbum = album.IdArtista.Select(a => a.IdArtista).ToList();

        var relacionados = await _context.Musica
            .AsNoTracking()
            .Include(m => m.IdArtista)
            .Where(m => m.IdAlbum != album.IdAlbum && m.IdArtista.Any(a => idsArtistasDoAlbum.Contains(a.IdArtista)))
            .Take(4)
            .Select(m => new MusicaCardViewModel
            {
                IdMusica = m.IdMusica,
                NomeMusica = m.NomeMusica,
                ImagemMusica = string.IsNullOrEmpty(m.ImagemMusica) ? "imgs/musica-padrao.png" : m.ImagemMusica,
                ArquivoMusica = m.ArquivoMusica ?? string.Empty,
                NomesArtistas = string.Join(", ", m.IdArtista.Select(a => a.Nome))
            })
            .ToListAsync();

        // Fallback caso o artista ainda não tenha outras músicas fora deste álbum
        if (!relacionados.Any())
        {
            relacionados = await _context.Musica
                .AsNoTracking()
                .Include(m => m.IdArtista)
                .Where(m => m.IdAlbum != album.IdAlbum)
                .OrderByDescending(m => m.IdMusica)
                .Take(4)
                .Select(m => new MusicaCardViewModel
                {
                    IdMusica = m.IdMusica,
                    NomeMusica = m.NomeMusica,
                    ImagemMusica = string.IsNullOrEmpty(m.ImagemMusica) ? "imgs/musica-padrao.png" : m.ImagemMusica,
                    ArquivoMusica = m.ArquivoMusica ?? string.Empty,
                    NomesArtistas = string.Join(", ", m.IdArtista.Select(a => a.Nome))
                })
                .ToListAsync();
        }

        var vm = new AlbumViewModel
        {
            IdAlbum = album.IdAlbum,
            TituloAlbum = album.TituloAlbum,
            ImagemAlbum = string.IsNullOrEmpty(album.ImagemAlbum) ? "imgs/album-padrao.png" : album.ImagemAlbum,
            NomesArtistas = album.IdArtista.Any()
                ? string.Join(", ", album.IdArtista.Select(a => a.Nome))
                : "Artista desconhecido",
            AnoLancamento = album.DataLancamento.Year.ToString(),
            TotalMusicas = faixasOrdenadas.Count,
            DuracaoTotal = DuracaoHelper.Total(totalSegundos),
            Faixas = faixasOrdenadas.Select((m, i) => new AlbumMusicaItemViewModel
            {
                IdMusica = m.IdMusica,
                Numero = i + 1,
                NomeMusica = m.NomeMusica,
                NomesArtistas = m.IdArtista.Any()
                    ? string.Join(", ", m.IdArtista.Select(a => a.Nome))
                    : "Artista desconhecido",
                Duracao = DuracaoHelper.Musica(m.DuracaoSegundos),
                ArquivoMusica = m.ArquivoMusica ?? string.Empty
            }).ToList(),
            RelacionadosArtista = relacionados
        };

        return View(vm);
    }
}