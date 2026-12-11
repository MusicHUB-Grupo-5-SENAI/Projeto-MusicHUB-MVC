using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using Projeto_MusicHUB_MVC_1.Data;
using Microsoft.EntityFrameworkCore;
using Projeto_MusicHUB_MVC_1.Models;
using System.Security.Claims;
using Projeto_MusicHUB_MVC_1.ViewModels;
using Projeto_MusicHUB_MVC_1.Helpers;

namespace Projeto_MusicHUB_MVC_1.Controllers;

[Authorize(Roles = "Ouvinte")]
public class PlaylistController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public PlaylistController(
        AppDbContext context,
        IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    private async Task<Ouvinte?> BuscarOuvinte()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userId, out int idUsuario))
        {
            return null;
        }

        var ouvinte = await _context.Ouvinte
            .FirstOrDefaultAsync(o => o.IdUsuario == idUsuario);

        return ouvinte;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Criar(CriarPlaylistViewModel model)
    {
        var ouvinte = await BuscarOuvinte();

        if (ouvinte == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var imagemPlaylist = "imgs/Playlist.png";

        if (model.Imagem != null)
        {
            if (!ImagemValida(model.Imagem))
            {
                return BadRequest("Imagem inválida.");
            }

            imagemPlaylist = await SalvarImagem(model.Imagem);
        }

        var playlist = new Playlist
        {
            NomePlaylist = model.NomePlaylist,
            DescricaoPlaylist = model.DescricaoPlaylist,
            ImagemPlaylist = imagemPlaylist,
            IdOuvinte = ouvinte.IdOuvinte
        };

        _context.Playlist.Add(playlist);

        await _context.SaveChangesAsync();

        return RedirectToAction("Favorito", "Home");
    }

    [HttpGet]
    public async Task<IActionResult> Index(int id)
    {
        var ouvinte = await BuscarOuvinte();

        if (ouvinte == null)
        {
            return NotFound();
        }

        var playlist = await _context.Playlist
            .AsNoTracking()
            .Include(p => p.IdOuvinteNavigation)
                .ThenInclude(o => o.IdUsuarioNavigation)
            .Include(p => p.IdMusica)
                .ThenInclude(m => m.IdArtista)
            .Include(p => p.IdMusica)
                .ThenInclude(m => m.IdGeneroMusical)
            .FirstOrDefaultAsync(p =>
                p.IdPlaylist == id &&
                p.IdOuvinte == ouvinte.IdOuvinte);

        if (playlist == null)
        {
            return NotFound();
        }

        var musicasFavoritas = await _context.FavoritoMusica
            .AsNoTracking()
            .Where(fm => fm.IdOuvinte == ouvinte.IdOuvinte)
            .Select(fm => fm.IdMusica)
            .ToListAsync();

        var musicas = playlist.IdMusica
            .OrderBy(m => m.IdMusica)
            .ToList();

        var totalSegundos = musicas.Sum(m => m.DuracaoSegundos);

        var idsMusicas = musicas
            .Select(m => m.IdMusica)
            .ToList();

        var idsGeneros = musicas
            .SelectMany(m => m.IdGeneroMusical)
            .Select(g => g.IdGeneroMusical)
            .Distinct()
            .ToList();

        var recomendacoes = await _context.Musica
            .AsNoTracking()
            .Include(m => m.IdArtista)
            .Where(m => !idsMusicas.Contains(m.IdMusica))
            .Where(m => idsGeneros.Count == 0 ||
                m.IdGeneroMusical.Any(g =>
                    idsGeneros.Contains(g.IdGeneroMusical)))
            .OrderByDescending(m => m.IdMusica)
            .Take(6)
            .ToListAsync();

        var viewModel = new PlaylistViewModel
        {
            IdPlaylist = playlist.IdPlaylist,
            NomePlaylist = playlist.NomePlaylist,
            DescricaoPlaylist = playlist.DescricaoPlaylist,
            ImagemPlaylist = playlist.ImagemPlaylist,
            NomeOuvinte = playlist.IdOuvinteNavigation
                .IdUsuarioNavigation.Nome,

            TotalMusicas = musicas.Count,
            DuracaoTotal = DuracaoHelper.Total(totalSegundos),

            Musicas = musicas.Select((m, i) => new PlaylistMusicaViewModel
            {
                IdMusica = m.IdMusica,
                Numero = i + 1,
                NomeMusica = m.NomeMusica,
                ImagemMusica = m.ImagemMusica,
                ArquivoMusica = m.ArquivoMusica,
                Duracao = DuracaoHelper.Musica(m.DuracaoSegundos),
                EhFavorita = musicasFavoritas.Contains(m.IdMusica),

                NomesArtistas = string.Join(", ",
                    m.IdArtista.Select(a => a.Nome)),

                Artistas = m.IdArtista.Select(a => new ArtistaViewModel
                {
                    IdArtista = a.IdArtista,
                    Nome = a.Nome
                }).ToList()

            }).ToList(),

            Recomendacoes = recomendacoes.Select(m => new PlaylistMusicaViewModel
            {
                IdMusica = m.IdMusica,
                NomeMusica = m.NomeMusica,
                ImagemMusica = m.ImagemMusica,
                ArquivoMusica = m.ArquivoMusica,
                Duracao = DuracaoHelper.Musica(m.DuracaoSegundos),
                EhFavorita = musicasFavoritas.Contains(m.IdMusica),

                NomesArtistas = string.Join(", ",
                    m.IdArtista.Select(a => a.Nome)),

                Artistas = m.IdArtista.Select(a => new ArtistaViewModel
                {
                    IdArtista = a.IdArtista,
                    Nome = a.Nome
                }).ToList()

            }).ToList()
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, CriarPlaylistViewModel model)
    {
        var ouvinte = await BuscarOuvinte();

        if (ouvinte == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var playlist = await _context.Playlist
            .FirstOrDefaultAsync(p =>
                p.IdPlaylist == id &&
                p.IdOuvinte == ouvinte.IdOuvinte);

        if (playlist == null)
        {
            return NotFound();
        }

        if (model.Imagem != null)
        {
            if (!ImagemValida(model.Imagem))
            {
                return BadRequest("Imagem inválida.");
            }

            playlist.ImagemPlaylist = await SalvarImagem(model.Imagem);
        }

        playlist.NomePlaylist = model.NomePlaylist;
        playlist.DescricaoPlaylist = model.DescricaoPlaylist;

        await _context.SaveChangesAsync();

        return RedirectToAction("Index", new { id = playlist.IdPlaylist });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Excluir(int id)
    {
        var ouvinte = await BuscarOuvinte();

        if (ouvinte == null)
        {
            return NotFound();
        }

        var playlist = await _context.Playlist
            .Include(p => p.IdMusica)
            .FirstOrDefaultAsync(p =>
                p.IdPlaylist == id &&
                p.IdOuvinte == ouvinte.IdOuvinte);

        if (playlist == null)
        {
            return NotFound();
        }

        playlist.IdMusica.Clear();

        _context.Playlist.Remove(playlist);

        await _context.SaveChangesAsync();

        return RedirectToAction("Favorito", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AdicionarMusica(int idPlaylist, int idMusica)
    {
        var ouvinte = await BuscarOuvinte();

        if (ouvinte == null)
        {
            return NotFound();
        }

        var playlist = await _context.Playlist
            .Include(p => p.IdMusica)
            .FirstOrDefaultAsync(p =>
                p.IdPlaylist == idPlaylist &&
                p.IdOuvinte == ouvinte.IdOuvinte);

        var musica = await _context.Musica
            .FirstOrDefaultAsync(m => m.IdMusica == idMusica);

        if (playlist == null || musica == null)
        {
            return NotFound();
        }

        if (!playlist.IdMusica.Any(m => m.IdMusica == idMusica))
        {
            playlist.IdMusica.Add(musica);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction("Index", new { id = idPlaylist });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoverMusica(int idPlaylist, int idMusica)
    {
        var ouvinte = await BuscarOuvinte();

        if (ouvinte == null)
        {
            return NotFound();
        }

        var playlist = await _context.Playlist
            .Include(p => p.IdMusica)
            .FirstOrDefaultAsync(p =>
                p.IdPlaylist == idPlaylist &&
                p.IdOuvinte == ouvinte.IdOuvinte);

        if (playlist == null)
        {
            return NotFound();
        }

        var musica = playlist.IdMusica
            .FirstOrDefault(m => m.IdMusica == idMusica);

        if (musica == null)
        {
            return NotFound();
        }

        playlist.IdMusica.Remove(musica);

        await _context.SaveChangesAsync();

        return RedirectToAction("Index", new { id = idPlaylist });
    }

    private async Task<string> SalvarImagem(IFormFile imagem)
    {
        var extensao = Path.GetExtension(imagem.FileName)
            .ToLowerInvariant();

        var nomeArquivo = Guid.NewGuid().ToString() + extensao;

        var pasta = Path.Combine(
            _environment.WebRootPath, "imgs", "playlists");

        Directory.CreateDirectory(pasta);

        var caminho = Path.Combine(pasta, nomeArquivo);

        using (var stream = new FileStream(caminho, FileMode.Create))
        {
            await imagem.CopyToAsync(stream);
        }

        return "imgs/playlists/" + nomeArquivo;
    }

    private bool ImagemValida(IFormFile imagem)
    {
        var extensoes = new[] { ".jpg", ".jpeg", ".png", ".webp" };

        var extensao = Path.GetExtension(imagem.FileName)
            .ToLowerInvariant();

        return extensoes.Contains(extensao) &&
               imagem.Length > 0 &&
               imagem.Length <= 5 * 1024 * 1024;
    }
}