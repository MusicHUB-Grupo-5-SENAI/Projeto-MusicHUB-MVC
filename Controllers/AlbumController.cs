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

        // Enquanto o banco ainda não tiver álbuns cadastrados, exibe os dados completos do catálogo inicial
        if (album == null)
        {
            var vmPadrao = new AlbumViewModel
            {
                IdAlbum = 0,
                TituloAlbum = "Contradições",
                ImagemAlbum = "imgs/aside_direito-Sal_e_pimenta.png",
                NomesArtistas = "Kayblack",
                AnoLancamento = "2023",
                TotalMusicas = 7,
                DuracaoTotal = "17 min 50 s",
                Faixas = new List<AlbumMusicaItemViewModel>
                {
                    new() { IdMusica = 1, Numero = 1, NomeMusica = "Desejos", NomesArtistas = "Kayblack, Marquinhos no Beat, Wall Hein", Duracao = "2:08", ArquivoMusica = "" },
                    new() { IdMusica = 2, Numero = 2, NomeMusica = "Segredo", NomesArtistas = "Kayblack, Marquinhos no Beat, Wall Hein", Duracao = "1:44", ArquivoMusica = "" },
                    new() { IdMusica = 3, Numero = 3, NomeMusica = "Preferida", NomesArtistas = "Kayblack, Wall Hein", Duracao = "2:10", ArquivoMusica = "" },
                    new() { IdMusica = 4, Numero = 4, NomeMusica = "Sal e Pimenta", NomesArtistas = "Kayblack, Veigh, Vulgo FK, WEY, Nagalli", Duracao = "3:26", ArquivoMusica = "" },
                    new() { IdMusica = 5, Numero = 5, NomeMusica = "Superficial", NomesArtistas = "Kayblack, Marquinhos no Beat, Wall Hein", Duracao = "2:16", ArquivoMusica = "" },
                    new() { IdMusica = 6, Numero = 6, NomeMusica = "Melhor Só", NomesArtistas = "Kayblack, Marquinhos no Beat, Wall Hein", Duracao = "3:49", ArquivoMusica = "" },
                    new() { IdMusica = 7, Numero = 7, NomeMusica = "C'est la vie (Bônus)", NomesArtistas = "Kayblack, Marquinhos no Beat, Wall Hein", Duracao = "2:04", ArquivoMusica = "" }
                },
                RelacionadosArtista = new List<MusicaCardViewModel>
                {
                    new() { IdMusica = 1, NomeMusica = "Carnivoro", NomesArtistas = "Mc Jacaré, Mc Lele JP, Mc Negão Original & DJ Japa NK", ImagemMusica = "imgs/novidades_semana-Carnivoro.png" },
                    new() { IdMusica = 2, NomeMusica = "Sorriso no rosto", NomesArtistas = "Mc IG", ImagemMusica = "imgs/novidades_semana-Sorriso_no_rosto.png" },
                    new() { IdMusica = 3, NomeMusica = "Medo bobo", NomesArtistas = "Maiara e Maraisa", ImagemMusica = "imgs/novidades_semana-Medo_bobo.png" },
                    new() { IdMusica = 4, NomeMusica = "Te esperando", NomesArtistas = "Luan santana", ImagemMusica = "imgs/novidades_semana-Te_esperando.png" }
                }
            };

            return View(vmPadrao);
        }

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