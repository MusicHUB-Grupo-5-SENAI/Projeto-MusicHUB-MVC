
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

    // GET: /Album/Index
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
                    ImagemMusica = string.IsNullOrEmpty(m.ImagemMusica)
                        ? "imgs/musica-padrao.png"
                        : m.ImagemMusica,
                    ArquivoMusica = m.ArquivoMusica ?? string.Empty,
                    NomesArtistas = string.Join(", ", m.IdArtista.Select(a => a.Nome))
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

    // GET: /Album/SelecionarCadastro
    [Authorize(Roles = "Administrador")]
    [HttpGet]
    public IActionResult SelecionarCadastro()
    {
        return View();
    }

    // GET: /Album/Cadastrar
    [Authorize(Roles = "Administrador")]
    [HttpGet]
    public async Task<IActionResult> Cadastrar()
    {
        var model = new CadastrarAlbumViewModel
        {
            ArtistasDisponiveis = await _context.Artista
                .AsNoTracking()
                .OrderBy(a => a.Nome)
                .ToListAsync()
        };

        return View(model);
    }

    // POST: /Album/Cadastrar
    [Authorize(Roles = "Administrador")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cadastrar(CadastrarAlbumViewModel model)
    {
        if (model.Foto == null || model.Foto.Length == 0)
        {
            ModelState.AddModelError(
                "Foto",
                "Selecione uma imagem para o álbum."
            );
        }
        else
        {
            var extensao = Path.GetExtension(model.Foto.FileName)
                .ToLowerInvariant();

            string[] extensoesPermitidas =
            {
                ".jpg", ".jpeg", ".png", ".webp"
            };

            if (!extensoesPermitidas.Contains(extensao))
            {
                ModelState.AddModelError(
                    "Foto",
                    "Formato de imagem inválido. Use JPG, PNG ou WEBP."
                );
            }
        }

        if (model.ArtistasSelecionados == null ||
            !model.ArtistasSelecionados.Any())
        {
            ModelState.AddModelError(
                "ArtistasSelecionados",
                "Selecione pelo menos um artista."
            );
        }
        else
        {
            var idsUnicos = model.ArtistasSelecionados
                .Distinct()
                .ToList();

            var quantidadeEncontrada = await _context.Artista
                .CountAsync(a => idsUnicos.Contains(a.IdArtista));

            if (quantidadeEncontrada != idsUnicos.Count)
            {
                ModelState.AddModelError(
                    "ArtistasSelecionados",
                    "Um ou mais artistas selecionados são inválidos."
                );
            }
        }

        if (!ModelState.IsValid)
        {
            model.ArtistasDisponiveis = await _context.Artista
                .AsNoTracking()
                .OrderBy(a => a.Nome)
                .ToListAsync();

            return View(model);
        }

        var pasta = Path.Combine(
            _environment.WebRootPath,
            "imgs",
            "albuns"
        );

        Directory.CreateDirectory(pasta);

        var extensaoArquivo = Path.GetExtension(model.Foto!.FileName)
            .ToLowerInvariant();

        var nomeArquivo = Guid.NewGuid().ToString() + extensaoArquivo;

        var caminho = Path.Combine(pasta, nomeArquivo);

        using (var stream = new FileStream(caminho, FileMode.Create))
        {
            await model.Foto.CopyToAsync(stream);
        }

        var artistas = await _context.Artista
            .Where(a => model.ArtistasSelecionados.Contains(a.IdArtista))
            .ToListAsync();

        var album = new Album
        {
            TituloAlbum = model.TituloAlbum,
            DataLancamento = model.DataLancamento!.Value,
            ImagemAlbum = "/imgs/albuns/" + nomeArquivo
        };

        foreach (var artista in artistas)
        {
            album.IdArtista.Add(artista);
        }

        _context.Album.Add(album);

        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Álbum cadastrado com sucesso!";

        return RedirectToAction(nameof(Index), new { id = album.IdAlbum });
    }
}
