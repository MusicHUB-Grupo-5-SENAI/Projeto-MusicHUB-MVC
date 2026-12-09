using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Projeto_MusicHUB_MVC_1.Data;
using Projeto_MusicHUB_MVC_1.Helpers;
using Projeto_MusicHUB_MVC_1.ViewModels;

namespace Projeto_MusicHUB_MVC_1.Controllers;

[Authorize]
public class MusicaController : Controller
{
    private readonly AppDbContext _context;

    public MusicaController(AppDbContext context)
    {
        _context = context;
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
                    .AnyAsync(fm => fm.IdOuvinte == ouvinte.IdOuvinte && fm.IdMusica == id);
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
            Artistas = musica.IdArtista.Select(a => new ArtistaResumoViewModel
            {
                IdArtista = a.IdArtista,
                Nome = a.Nome,
                Foto = string.IsNullOrEmpty(a.ImagemArtista) ? "imgs/artista-padrao.png" : a.ImagemArtista
            }).ToList(),
            Generos = musica.IdGeneroMusical.Select(g => g.Nome).ToList()
        };

        return View(viewModel);
    }
}