using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto_MusicHUB_MVC_1.Data;
using Projeto_MusicHUB_MVC_1.Models;
using Projeto_MusicHUB_MVC_1.ViewModels;
using System.Security.Claims;

namespace Projeto_MusicHUB_MVC_1.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    // =====================================
    // HOME
    // =====================================

    public async Task<IActionResult> Index()
    {
        var musicasRecomendadas = await _context.Musica
            .AsNoTracking()
            .Include(m => m.IdArtista)
            .OrderBy(m => m.IdMusica)
            .Take(9)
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

        // Novidades da semana

        var novidadesSemana = await _context.Musica
            .AsNoTracking()
            .Include(m => m.IdArtista)
            .OrderByDescending(m => m.IdMusica)
            .Take(8)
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

        // Todos os artistas

        var artistas = await _context.Artista
            .AsNoTracking()
            .OrderBy(a =>
                a.Nome == "MC IG" ? 0 :
                a.Nome == "Matuê" ? 1 :
                a.Nome == "Marília Mendonça" ? 2 :
                a.Nome == "Péricles" ? 3 : 4)
            .ThenByDescending(a => !string.IsNullOrEmpty(a.ImagemArtista))
            .ThenBy(a => a.IdArtista)
            .Select(a => new ArtistaCardViewModel
            {
                IdArtista = a.IdArtista,
                Nome = a.Nome,
                ImagemArtista = string.IsNullOrEmpty(a.ImagemArtista)
                    ? "imgs/artista-padrao.png"
                    : a.ImagemArtista
            })
            .ToListAsync();

        // Todas as estações

        var estacoes = await _context.Estacao
            .AsNoTracking()
            .OrderBy(e => e.IdEstacao)
            .Select(e => new EstacaoCardViewModel
            {
                IdEstacao = e.IdEstacao,
                NomeEstacao = e.NomeEstacao,
                ImagemEstacao = string.IsNullOrEmpty(e.ImagemEstacao)
                    ? "imgs/estacao-padrao.png"
                    : e.ImagemEstacao
            })
            .ToListAsync();

        var viewModel = new HomeIndexViewModel
        {
            MusicasRecomendadas = musicasRecomendadas,
            NovidadesSemana = novidadesSemana,
            Artistas = artistas,
            Estacoes = estacoes
        };

        return View(viewModel);
    }

    // =====================================
    // EXPLORE
    // =====================================

    public async Task<IActionResult> Explore()
    {
        // Músicas em alta

        var musicasEmAlta = await _context.Musica
            .AsNoTracking()
            .Include(m => m.IdArtista)
            .OrderByDescending(m => m.IdMusica)
            .Take(8)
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

        // Todos os álbuns disponíveis

        var albuns = await _context.Album
            .AsNoTracking()
            .Include(al => al.IdArtista)
            .OrderByDescending(al => al.IdAlbum)
            .Select(al => new AlbumCardViewModel
            {
                IdAlbum = al.IdAlbum,
                TituloAlbum = al.TituloAlbum,
                ImagemAlbum = string.IsNullOrEmpty(al.ImagemAlbum)
                    ? "imgs/album-padrao.png"
                    : al.ImagemAlbum,
                NomesArtistas = string.Join(", ", al.IdArtista.Select(a => a.Nome)),

                Artistas = al.IdArtista.Select(a => new ArtistaViewModel
                {
                    IdArtista = a.IdArtista,
                    Nome = a.Nome
                }).ToList()
            })
            .ToListAsync();

        var viewModel = new HomeExploreViewModel
        {
            MusicasEmAlta = musicasEmAlta,
            Albuns = albuns
        };

        return View(viewModel);
    }

    // =====================================
    // FAVORITOS
    // =====================================

    [Authorize(Roles = "Ouvinte")]
    public async Task<IActionResult> Favorito()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdStr, out var idUsuario))
        {
            return Forbid();
        }

        var ouvinte = await _context.Ouvinte
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.IdUsuario == idUsuario);

        if (ouvinte == null)
        {
            return View(new HomeFavoritoViewModel());
        }

        // Playlists do ouvinte

        var playlists = await _context.Playlist
            .AsNoTracking()
            .Where(p => p.IdOuvinte == ouvinte.IdOuvinte)
            .OrderByDescending(p => p.IdPlaylist)
            .Select(p => new PlaylistCardViewModel
            {
                IdPlaylist = p.IdPlaylist,
                NomePlaylist = p.NomePlaylist,
                ImagemPlaylist = string.IsNullOrEmpty(p.ImagemPlaylist)
                    ? "imgs/Playlist.png"
                    : p.ImagemPlaylist
            })
            .ToListAsync();

        // Artistas favoritos

        var artistasFavoritos = await _context.FavoritoArtista
            .AsNoTracking()
            .Where(fa => fa.IdOuvinte == ouvinte.IdOuvinte)
            .OrderByDescending(fa => fa.IdFavoritoArtista)
            .Select(fa => new ArtistaCardViewModel
            {
                IdArtista = fa.IdArtistaNavigation.IdArtista,
                Nome = fa.IdArtistaNavigation.Nome,
                ImagemArtista = string.IsNullOrEmpty(fa.IdArtistaNavigation.ImagemArtista)
                    ? "imgs/artista-padrao.png"
                    : fa.IdArtistaNavigation.ImagemArtista
            })
            .ToListAsync();

        // Músicas favoritas

        var musicasFavoritas = await _context.FavoritoMusica
            .AsNoTracking()
            .Where(fm => fm.IdOuvinte == ouvinte.IdOuvinte)
            .OrderByDescending(fm => fm.IdFavoritoMusica)
            .Select(fm => new MusicaCardViewModel
            {
                IdMusica = fm.IdMusicaNavigation.IdMusica,
                NomeMusica = fm.IdMusicaNavigation.NomeMusica,
                ImagemMusica = string.IsNullOrEmpty(fm.IdMusicaNavigation.ImagemMusica)
                    ? "imgs/musica-padrao.png"
                    : fm.IdMusicaNavigation.ImagemMusica,
                ArquivoMusica = fm.IdMusicaNavigation.ArquivoMusica ?? string.Empty,
                NomesArtistas = string.Join(", ",
                    fm.IdMusicaNavigation.IdArtista.Select(a => a.Nome)),

                Artistas = fm.IdMusicaNavigation.IdArtista
                    .Select(a => new ArtistaViewModel
                    {
                        IdArtista = a.IdArtista,
                        Nome = a.Nome
                    }).ToList()
            })
            .ToListAsync();

        // Álbuns favoritos

        var albunsFavoritos = await _context.FavoritoAlbum
            .AsNoTracking()
            .Where(fal => fal.IdOuvinte == ouvinte.IdOuvinte)
            .OrderByDescending(fal => fal.IdFavoritoAlbum)
            .Select(fal => new AlbumCardViewModel
            {
                IdAlbum = fal.IdAlbumNavigation.IdAlbum,
                TituloAlbum = fal.IdAlbumNavigation.TituloAlbum,
                ImagemAlbum = string.IsNullOrEmpty(fal.IdAlbumNavigation.ImagemAlbum)
                    ? "imgs/album-padrao.png"
                    : fal.IdAlbumNavigation.ImagemAlbum,
                NomesArtistas = string.Join(", ",
                    fal.IdAlbumNavigation.IdArtista.Select(a => a.Nome)),

                Artistas = fal.IdAlbumNavigation.IdArtista
                    .Select(a => new ArtistaViewModel
                    {
                        IdArtista = a.IdArtista,
                        Nome = a.Nome
                    }).ToList()
            })
            .ToListAsync();

        // Estações favoritas

        var estacoesFavoritas = await _context.Estacao
            .AsNoTracking()
            .Where(e => _context.Set<FavoritoEstacao>()
                .Any(fe => fe.IdEstacao == e.IdEstacao &&
                           fe.IdOuvinte == ouvinte.IdOuvinte))
            .OrderBy(e => e.IdEstacao)
            .Select(e => new EstacaoCardViewModel
            {
                IdEstacao = e.IdEstacao,
                NomeEstacao = e.NomeEstacao,
                ImagemEstacao = string.IsNullOrEmpty(e.ImagemEstacao)
                    ? "imgs/estacao-padrao.png"
                    : e.ImagemEstacao
            })
            .ToListAsync();

        var viewModel = new HomeFavoritoViewModel
        {
            Playlists = playlists,
            ArtistasFavoritos = artistasFavoritos,
            MusicasFavoritas = musicasFavoritas,
            AlbunsFavoritos = albunsFavoritos,
            EstacoesFavoritas = estacoesFavoritas
        };

        return View(viewModel);
    }
}