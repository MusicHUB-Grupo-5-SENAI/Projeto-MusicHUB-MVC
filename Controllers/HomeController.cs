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

    public async Task<IActionResult> Index()
    {
        var musicasRecomendadas = await _context.Musica
            .AsNoTracking()
            .Include(m => m.IdArtista)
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

        var novidadesSemana = await _context.Musica
            .AsNoTracking()
            .Include(m => m.IdArtista)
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

        var artistas = await _context.Artista
            .AsNoTracking()
            .Where(a => a.Nome == "MC IG" ||
                        a.Nome == "Matuê" ||
                        a.Nome == "Marília Mendonça" ||
                        a.Nome == "Péricles")
            .Select(a => new ArtistaCardViewModel
            {
                IdArtista = a.IdArtista,
                Nome = a.Nome,
                ImagemArtista = string.IsNullOrEmpty(a.ImagemArtista)
                    ? "imgs/artista-padrao.png"
                    : a.ImagemArtista
            })
            .ToListAsync();

        var estacoes = await _context.Estacao
            .AsNoTracking()
            .Take(6)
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

    public async Task<IActionResult> Explore()
    {
        var musicasEmAlta = await _context.Musica
            .AsNoTracking()
            .Include(m => m.IdArtista)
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

    [Authorize(Roles = "Ouvinte")]
    public async Task<IActionResult> Favorito()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        int.TryParse(userIdStr, out var idUsuario);

        var ouvinte = await _context.Ouvinte
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.IdUsuario == idUsuario);

        if (ouvinte == null)
        {
            return View(new HomeFavoritoViewModel());
        }

        var playlists = await _context.Playlist
            .AsNoTracking()
            .Where(p => p.IdOuvinte == ouvinte.IdOuvinte)
            .Select(p => new PlaylistCardViewModel
            {
                IdPlaylist = p.IdPlaylist,
                NomePlaylist = p.NomePlaylist,
                ImagemPlaylist = string.IsNullOrEmpty(p.ImagemPlaylist)
                    ? "imgs/Playlist.png"
                    : p.ImagemPlaylist
            })
            .ToListAsync();

        var artistasFavoritos = await _context.FavoritoArtista
            .AsNoTracking()
            .Where(fa => fa.IdOuvinte == ouvinte.IdOuvinte)
            .Select(fa => new ArtistaCardViewModel
            {
                IdArtista = fa.IdArtistaNavigation.IdArtista,
                Nome = fa.IdArtistaNavigation.Nome,
                ImagemArtista = string.IsNullOrEmpty(fa.IdArtistaNavigation.ImagemArtista)
                    ? "imgs/artista-padrao.png"
                    : fa.IdArtistaNavigation.ImagemArtista
            })
            .ToListAsync();

        var musicasFavoritas = await _context.FavoritoMusica
            .AsNoTracking()
            .Where(fm => fm.IdOuvinte == ouvinte.IdOuvinte)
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

        var albunsFavoritos = await _context.FavoritoAlbum
            .AsNoTracking()
            .Where(fal => fal.IdOuvinte == ouvinte.IdOuvinte)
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

        var estacoesFavoritas = await _context.Estacao
            .AsNoTracking()
            .Where(e => _context.Set<FavoritoEstacao>()
                .Any(fe => fe.IdEstacao == e.IdEstacao &&
                           fe.IdOuvinte == ouvinte.IdOuvinte))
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