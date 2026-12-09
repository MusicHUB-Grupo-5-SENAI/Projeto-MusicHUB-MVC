using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto_MusicHUB_MVC_1.Data;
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
                ImagemMusica = string.IsNullOrEmpty(m.ImagemMusica) ? "imgs/musica-padrao.png" : m.ImagemMusica,
                ArquivoMusica = m.ArquivoMusica ?? string.Empty,
                NomesArtistas = string.Join(", ", m.IdArtista.Select(a => a.Nome))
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
                ImagemMusica = string.IsNullOrEmpty(m.ImagemMusica) ? "imgs/musica-padrao.png" : m.ImagemMusica,
                ArquivoMusica = m.ArquivoMusica ?? string.Empty,
                NomesArtistas = string.Join(", ", m.IdArtista.Select(a => a.Nome))
            })
            .ToListAsync();

        var artistas = await _context.Artista
            .AsNoTracking()
            .Take(6)
            .Select(a => new ArtistaCardViewModel
            {
                IdArtista = a.IdArtista,
                Nome = a.Nome,
                ImagemArtista = string.IsNullOrEmpty(a.ImagemArtista) ? "imgs/artista-padrao.png" : a.ImagemArtista
            })
            .ToListAsync();

        var estacoes = await _context.Estacao
            .AsNoTracking()
            .Take(6)
            .Select(e => new EstacaoCardViewModel
            {
                IdEstacao = e.IdEstacao,
                NomeEstacao = e.NomeEstacao,
                ImagemEstacao = string.IsNullOrEmpty(e.ImagemEstacao) ? "imgs/estacao-padrao.png" : e.ImagemEstacao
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
        // 1. Músicas em Alta (ordenadas por quantidade de favoritos no banco)
        var musicasEmAlta = await _context.Musica
            .AsNoTracking()
            .Include(m => m.IdArtista)
            .OrderByDescending(m => m.FavoritoMusica.Count)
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

        // 2. Estilos em Alta (busca da tabela GeneroMusical e associa com suas imagens em imgs/)
        var estilosEmAlta = await _context.GeneroMusical
            .AsNoTracking()
            .Take(4)
            .Select(g => new GeneroCardViewModel
            {
                IdGeneroMusical = g.IdGeneroMusical,
                Nome = g.Nome,
                ImagemGenero = $"imgs/{g.Nome}.png"
            })
            .ToListAsync();

        var viewModel = new HomeExploreViewModel
        {
            MusicasEmAlta = musicasEmAlta,
            EstilosEmAlta = estilosEmAlta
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
                ImagemPlaylist = string.IsNullOrEmpty(p.ImagemPlaylist) ? "imgs/Playlist.png" : p.ImagemPlaylist
            })
            .ToListAsync();

        var artistasFavoritos = await _context.FavoritoArtista
            .AsNoTracking()
            .Where(fa => fa.IdOuvinte == ouvinte.IdOuvinte)
            .Select(fa => new ArtistaCardViewModel
            {
                IdArtista = fa.IdArtistaNavigation.IdArtista,
                Nome = fa.IdArtistaNavigation.Nome,
                ImagemArtista = string.IsNullOrEmpty(fa.IdArtistaNavigation.ImagemArtista) ? "imgs/artista-padrao.png" : fa.IdArtistaNavigation.ImagemArtista
            })
            .ToListAsync();

        var musicasFavoritas = await _context.FavoritoMusica
            .AsNoTracking()
            .Where(fm => fm.IdOuvinte == ouvinte.IdOuvinte)
            .Select(fm => new MusicaCardViewModel
            {
                IdMusica = fm.IdMusicaNavigation.IdMusica,
                NomeMusica = fm.IdMusicaNavigation.NomeMusica,
                ImagemMusica = string.IsNullOrEmpty(fm.IdMusicaNavigation.ImagemMusica) ? "imgs/musica-padrao.png" : fm.IdMusicaNavigation.ImagemMusica,
                ArquivoMusica = fm.IdMusicaNavigation.ArquivoMusica ?? string.Empty,
                NomesArtistas = string.Join(", ", fm.IdMusicaNavigation.IdArtista.Select(a => a.Nome))
            })
            .ToListAsync();

        var albunsFavoritos = await _context.FavoritoAlbum
            .AsNoTracking()
            .Where(fal => fal.IdOuvinte == ouvinte.IdOuvinte)
            .Select(fal => new AlbumCardViewModel
            {
                IdAlbum = fal.IdAlbumNavigation.IdAlbum,
                TituloAlbum = fal.IdAlbumNavigation.TituloAlbum,
                ImagemAlbum = string.IsNullOrEmpty(fal.IdAlbumNavigation.ImagemAlbum) ? "imgs/album-padrao.png" : fal.IdAlbumNavigation.ImagemAlbum,
                NomesArtistas = string.Join(", ", fal.IdAlbumNavigation.IdArtista.Select(a => a.Nome))
            })
            .ToListAsync();

        var viewModel = new HomeFavoritoViewModel
        {
            Playlists = playlists,
            ArtistasFavoritos = artistasFavoritos,
            MusicasFavoritas = musicasFavoritas,
            AlbunsFavoritos = albunsFavoritos
        };

        return View(viewModel);
    }
}