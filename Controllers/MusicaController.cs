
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
public class MusicaController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public MusicaController(
        AppDbContext context,
        IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    // Rota: /Musica/Index/1
    [HttpGet]
    public async Task<IActionResult> Index(int id)
    {
        var musica = await _context.Musica
            .AsNoTracking()
            .Include(m => m.IdAlbumNavigation)
            .Include(m => m.IdArtista)
            .Include(m => m.IdGeneroMusical)
            .FirstOrDefaultAsync(m => m.IdMusica == id);

        if (musica == null)
        {
            return NotFound();
        }

        bool ehFavorita = false;
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (User.IsInRole("Ouvinte") && int.TryParse(userIdClaim, out int idUsuario))
        {
            var ouvinte = await _context.Ouvinte
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.IdUsuario == idUsuario);

            if (ouvinte != null)
            {
                ehFavorita = await _context.FavoritoMusica
                    .AsNoTracking()
                    .AnyAsync(fm =>
                        fm.IdOuvinte == ouvinte.IdOuvinte &&
                        fm.IdMusica == id);
            }
        }

        var viewModel = new MusicaViewModel
        {
            IdMusica = musica.IdMusica,
            NomeMusica = musica.NomeMusica,
            ImagemMusica = musica.ImagemMusica,
            ArquivoMusica = musica.ArquivoMusica,
            AnoLancamento = musica.DataLancamento.Year,
            DataLancamentoFormatada = musica.DataLancamento.ToString("dd/MM/yyyy"),
            DuracaoFormatada = DuracaoHelper.Musica(musica.DuracaoSegundos),
            IdAlbum = musica.IdAlbum,
            TituloAlbum = musica.IdAlbumNavigation?.TituloAlbum,
            EhFavorita = ehFavorita,

            Artistas = musica.IdArtista.Select(a => new ArtistaViewModel
            {
                IdArtista = a.IdArtista,
                Nome = a.Nome,
                ImagemArtista = string.IsNullOrEmpty(a.ImagemArtista)
                    ? "imgs/artista-padrao.png"
                    : a.ImagemArtista
            }).ToList(),

            Generos = musica.IdGeneroMusical
                .Select(g => g.Nome)
                .ToList()
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleFavorito(int idMusica)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!User.IsInRole("Ouvinte") || !int.TryParse(userIdClaim, out int idUsuario))
        {
            return Forbid();
        }

        var ouvinte = await _context.Ouvinte
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.IdUsuario == idUsuario);

        if (ouvinte == null)
        {
            return NotFound();
        }

        bool musicaExiste = await _context.Musica
            .AnyAsync(m => m.IdMusica == idMusica);

        if (!musicaExiste)
        {
            return NotFound();
        }

        var favorito = await _context.FavoritoMusica
            .FirstOrDefaultAsync(fm =>
                fm.IdOuvinte == ouvinte.IdOuvinte &&
                fm.IdMusica == idMusica);

        if (favorito == null)
        {
            var novoFavorito = new FavoritoMusica
            {
                IdOuvinte = ouvinte.IdOuvinte,
                IdMusica = idMusica
            };

            _context.FavoritoMusica.Add(novoFavorito);
        }
        else
        {
            _context.FavoritoMusica.Remove(favorito);
        }

        await _context.SaveChangesAsync();

        return Ok(new { favoritada = favorito == null });
    }
}
