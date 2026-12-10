using System.Security.Claims;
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
    private readonly IWebHostEnvironment _environment;

    public AlbumController(
        AppDbContext context,
        IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    public async Task<IActionResult> Index(int id)
    {
        var album = await _context.Album
            .AsTracking()
            .Include(a => a.IdArtista)
            .Include(a => a.Musica)
                .ThenInclude(m => m.IdArtista)
            .FirstOrDefaultAsync(a => a.IdAlbum == id);

        // Enquanto o banco ainda não tiver álbuns cadastrados, exibe os dados completos do catálogo inicial
        if (album == null)
        {
            return NotFound();
        }

        bool ehFavorito = false;
        var musicasFavoritas = new List<int>();

        if (User.IsInRole("Ouvinte"))
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (int.TryParse(userIdStr, out var idUsuario))
            {
                var ouvinte = await _context.Ouvinte
                    .FirstOrDefaultAsync(o => o.IdUsuario == idUsuario);

                if (ouvinte != null)
                {
                    ehFavorito = await _context.FavoritoAlbum
                        .AnyAsync(fa => fa.IdAlbum == id &&
                                       fa.IdOuvinte == ouvinte.IdOuvinte);

                    musicasFavoritas = await _context.FavoritoMusica
                        .Where(fm => fm.IdOuvinte == ouvinte.IdOuvinte)
                        .Select(fm => fm.IdMusica)
                        .ToListAsync();
                }
            }
        }

        var faixasOrdenadas = album.Musica
            .OrderBy(m => m.IdMusica)
            .ToList();

        var totalSegundos = faixasOrdenadas.Sum(m => m.DuracaoSegundos);

        var idsArtistasDoAlbum = album.IdArtista
            .Select(a => a.IdArtista)
            .ToList();

        var relacionados = await _context.Musica
            .AsNoTracking()
            .Include(m => m.IdArtista)
            .Where(m => m.IdAlbum != album.IdAlbum &&
                        m.IdArtista.Any(a => idsArtistasDoAlbum.Contains(a.IdArtista)))
            .Take(4)
            .Select(m => new MusicaCardViewModel
            {
                IdMusica = m.IdMusica,
                NomeMusica = m.NomeMusica,

                ImagemMusica = string.IsNullOrEmpty(m.ImagemMusica)
                    ? "imgs/musica-padrao.png"
                    : m.ImagemMusica,

                ArquivoMusica = m.ArquivoMusica ?? string.Empty,
                NomesArtistas = string.Join(", ", m.IdArtista.Select(a => a.Nome)),

                Artistas = m.IdArtista.Select(a => new ArtistaViewModel
                {
                    IdArtista = a.IdArtista,
                    Nome = a.Nome
                }).ToList()
            })
            .ToListAsync();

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

                    ImagemMusica = string.IsNullOrEmpty(m.ImagemMusica)
                        ? "imgs/musica-padrao.png"
                        : m.ImagemMusica,

                    ArquivoMusica = m.ArquivoMusica ?? string.Empty,
                    NomesArtistas = string.Join(", ", m.IdArtista.Select(a => a.Nome)),

                    Artistas = m.IdArtista.Select(a => new ArtistaViewModel
                    {
                        IdArtista = a.IdArtista,
                        Nome = a.Nome
                    }).ToList()
                })
                .ToListAsync();
        }

        var vm = new AlbumViewModel
        {
            IdAlbum = album.IdAlbum,
            TituloAlbum = album.TituloAlbum,

            ImagemAlbum = string.IsNullOrEmpty(album.ImagemAlbum)
                ? "imgs/album-padrao.png"
                : album.ImagemAlbum,

            NomesArtistas = album.IdArtista.Any()
                ? string.Join(", ", album.IdArtista.Select(a => a.Nome))
                : "Artista desconhecido",

            Artistas = album.IdArtista.Select(a => new ArtistaViewModel
            {
                IdArtista = a.IdArtista,
                Nome = a.Nome
            }).ToList(),

            AnoLancamento = album.DataLancamento.Year.ToString(),
            TotalMusicas = faixasOrdenadas.Count,
            DuracaoTotal = DuracaoHelper.Total(totalSegundos),
            EhFavorito = ehFavorito,

            Faixas = faixasOrdenadas.Select((m, i) => new AlbumMusicaItemViewModel
            {
                IdMusica = m.IdMusica,
                Numero = i + 1,
                NomeMusica = m.NomeMusica,

                NomesArtistas = m.IdArtista.Any()
                    ? string.Join(", ", m.IdArtista.Select(a => a.Nome))
                    : "Artista desconhecido",

                Artistas = m.IdArtista.Select(a => new ArtistaViewModel
                {
                    IdArtista = a.IdArtista,
                    Nome = a.Nome
                }).ToList(),

                Duracao = DuracaoHelper.Musica(m.DuracaoSegundos),
                ArquivoMusica = m.ArquivoMusica ?? string.Empty,
                EhFavorita = musicasFavoritas.Contains(m.IdMusica)

            }).ToList(),

            RelacionadosArtista = relacionados
        };

        return View(vm);
    }

    [Authorize(Roles = "Ouvinte")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleFavorito(int idAlbum)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdStr, out var idUsuario))
        {
            return Unauthorized();
        }

        var ouvinte = await _context.Ouvinte
            .FirstOrDefaultAsync(o => o.IdUsuario == idUsuario);

        if (ouvinte == null)
        {
            return NotFound();
        }

        var albumExiste = await _context.Album
            .AnyAsync(a => a.IdAlbum == idAlbum);

        if (!albumExiste)
        {
            return NotFound();
        }

        var favorito = await _context.FavoritoAlbum
            .FirstOrDefaultAsync(fa =>
                fa.IdAlbum == idAlbum &&
                fa.IdOuvinte == ouvinte.IdOuvinte);

        if (favorito == null)
        {
            _context.FavoritoAlbum.Add(new FavoritoAlbum
            {
                IdAlbum = idAlbum,
                IdOuvinte = ouvinte.IdOuvinte
            });
        }
        else
        {
            _context.FavoritoAlbum.Remove(favorito);
        }

        await _context.SaveChangesAsync();

        return Ok(new
        {
            favoritada = favorito == null
        });
    }
}
