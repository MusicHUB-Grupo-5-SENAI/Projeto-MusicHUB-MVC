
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


    // =====================================
    // EXIBIÇÃO DO ÁLBUM
    // =====================================

    public async Task<IActionResult> Index(int id)
    {
        var album = await _context.Album
            .AsTracking()
            .Include(a => a.IdArtista)
            .Include(a => a.Musica)
                .ThenInclude(m => m.IdArtista)
            .FirstOrDefaultAsync(a => a.IdAlbum == id);

        if (album == null)
        {
            return NotFound();
        }

        bool ehFavorito = false;

        var musicasFavoritas = new List<int>();

        if (User.IsInRole("Ouvinte"))
        {
            var userIdStr = User.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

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

        var totalSegundos = faixasOrdenadas
            .Sum(m => m.DuracaoSegundos);


        // Buscar músicas relacionadas aos artistas do álbum

        var idsArtistasDoAlbum = album.IdArtista
            .Select(a => a.IdArtista)
            .ToList();

        var relacionados = await _context.Musica
            .AsNoTracking()
            .Include(m => m.IdArtista)
            .Where(m =>
                m.IdAlbum != album.IdAlbum &&
                m.IdArtista.Any(a =>
                    idsArtistasDoAlbum.Contains(a.IdArtista)))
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

                NomesArtistas = string.Join(", ",
                    m.IdArtista.Select(a => a.Nome)),

                Artistas = m.IdArtista.Select(a => new ArtistaViewModel
                {
                    IdArtista = a.IdArtista,
                    Nome = a.Nome

                }).ToList()

            }).ToListAsync();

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

            Faixas = faixasOrdenadas.Select((m, i) =>
                new AlbumMusicaItemViewModel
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


    // =====================================
    // CADASTRAR ÁLBUM - GET
    // =====================================

    private async Task<List<Musica>> BuscarMusicasDisponiveis(int? idAlbum = null)
    {
        return await _context.Musica.AsNoTracking()
            .Where(m => m.IdAlbum == null || m.IdAlbum == idAlbum)
            .OrderBy(m => m.NomeMusica)
            .ToListAsync();
    }

    private async Task<List<Musica>> ValidarMusicas(List<int>? selecionadas, int? idAlbum = null)
    {
        var ids = selecionadas?.Distinct().ToList() ?? new List<int>();
        var musicas = await _context.Musica.AsTracking()
            .Where(m => ids.Contains(m.IdMusica) &&
                (m.IdAlbum == null || m.IdAlbum == idAlbum))
            .ToListAsync();

        if (ids.Count == 0)
            ModelState.AddModelError("MusicasSelecionadas", "Selecione pelo menos uma música.");
        else if (musicas.Count != ids.Count)
            ModelState.AddModelError("MusicasSelecionadas", "Uma ou mais músicas são inválidas ou pertencem a outro álbum.");

        return musicas;
    }

    [Authorize(Roles = "Administrador")]
    [HttpGet]
    public async Task<IActionResult> Cadastrar()
    {
        var model = new CadastrarAlbumViewModel
        {
            MusicasDisponiveis = await BuscarMusicasDisponiveis(),
            ArtistasDisponiveis = await _context.Artista
                .AsNoTracking()
                .OrderBy(a => a.Nome)
                .ToListAsync()
        };

        return View(model);
    }


    // =====================================
    // CADASTRAR ÁLBUM - POST
    // =====================================

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cadastrar(
        CadastrarAlbumViewModel model)
    {

        // Validação da imagem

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
                ".jpg",
                ".jpeg",
                ".png",
                ".webp"
            };

            if (!extensoesPermitidas.Contains(extensao))
            {
                ModelState.AddModelError(
                    "Foto",
                    "Formato de imagem inválido. Use JPG, PNG ou WEBP."
                );
            }
        }


        // Validação dos artistas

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


        // Retornar formulário caso existam erros

        var musicas = await ValidarMusicas(model.MusicasSelecionadas);

        if (!ModelState.IsValid)
        {
            model.ArtistasDisponiveis = await _context.Artista
                .AsNoTracking()
                .OrderBy(a => a.Nome)
                .ToListAsync();

            model.MusicasDisponiveis = await BuscarMusicasDisponiveis();
            return View(model);
        }


        // Criar pasta para armazenar as imagens

        var pasta = Path.Combine(
            _environment.WebRootPath,
            "imgs",
            "albuns"
        );

        Directory.CreateDirectory(pasta);


        // Gerar nome único para a imagem

        var extensaoArquivo = Path.GetExtension(model.Foto!.FileName)
            .ToLowerInvariant();

        var nomeArquivo = Guid.NewGuid().ToString() + extensaoArquivo;

        var caminho = Path.Combine(pasta, nomeArquivo);


        // Salvar imagem

        using (var stream = new FileStream(caminho, FileMode.Create))
        {
            await model.Foto.CopyToAsync(stream);
        }


        // Buscar artistas selecionados

        var artistas = await _context.Artista
            .Where(a => model.ArtistasSelecionados.Contains(a.IdArtista))
            .ToListAsync();


        // Criar álbum

        var album = new Album
        {
            TituloAlbum = model.TituloAlbum,

            DataLancamento = model.DataLancamento!.Value,

            ImagemAlbum = "/imgs/albuns/" + nomeArquivo
        };


        // Relacionar artistas ao álbum

        foreach (var artista in artistas)
        {
            album.IdArtista.Add(artista);
        }


        // Salvar no banco de dados

        foreach (var musica in musicas)
        {
            album.Musica.Add(musica);
        }

        _context.Album.Add(album);

        await _context.SaveChangesAsync();


        // Mensagem de sucesso

        TempData["Sucesso"] = "Álbum cadastrado com sucesso!";


        // Redirecionar para o álbum cadastrado

        return RedirectToAction(
            nameof(Index),
            new { id = album.IdAlbum }
        );
    }


    // =====================================
    // EDITAR ÁLBUM - GET
    // =====================================

    [Authorize(Roles = "Administrador")]
    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var album = await _context.Album
            .AsNoTracking()
            .Include(a => a.IdArtista)
            .Include(a => a.Musica)
            .FirstOrDefaultAsync(a => a.IdAlbum == id);

        if (album == null)
        {
            return NotFound();
        }


        // Preencher formulário com os dados atuais

        var model = new EditarAlbumViewModel
        {
            IdAlbum = album.IdAlbum,

            TituloAlbum = album.TituloAlbum,

            DataLancamento = album.DataLancamento,

            ImagemAtual = album.ImagemAlbum,

            ArtistasSelecionados = album.IdArtista
                .Select(a => a.IdArtista)
                .ToList(),

            MusicasSelecionadas = album.Musica.Select(m => m.IdMusica).ToList(),
            MusicasDisponiveis = await BuscarMusicasDisponiveis(id),
            ArtistasDisponiveis = await _context.Artista
                .AsNoTracking()
                .OrderBy(a => a.Nome)
                .ToListAsync()
        };

        return View(model);
    }


    // =====================================
    // EDITAR ÁLBUM - POST
    // =====================================

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(
        int id,
        EditarAlbumViewModel model)
    {
        if (id != model.IdAlbum)
        {
            return BadRequest();
        }


        // Buscar álbum

        var album = await _context.Album
            .AsTracking()
            .Include(a => a.IdArtista)
            .Include(a => a.Musica)
            .FirstOrDefaultAsync(a => a.IdAlbum == id);

        if (album == null)
        {
            return NotFound();
        }

        model.ImagemAtual = album.ImagemAlbum;


        // Validar nova imagem, caso selecionada

        if (model.Foto != null)
        {
            var extensao = Path.GetExtension(model.Foto.FileName)
                .ToLowerInvariant();

            string[] extensoesPermitidas =
            {
                ".jpg",
                ".jpeg",
                ".png",
                ".webp"
            };

            if (model.Foto.Length == 0)
            {
                ModelState.AddModelError(
                    "Foto",
                    "Selecione uma imagem válida."
                );
            }
            else if (!extensoesPermitidas.Contains(extensao))
            {
                ModelState.AddModelError(
                    "Foto",
                    "Formato de imagem inválido. Use JPG, PNG ou WEBP."
                );
            }
        }


        // Validar artistas selecionados

        var idsUnicos = model.ArtistasSelecionados?
            .Distinct()
            .ToList() ?? new List<int>();

        var artistas = new List<Artista>();

        if (!idsUnicos.Any())
        {
            ModelState.AddModelError(
                "ArtistasSelecionados",
                "Selecione pelo menos um artista."
            );
        }
        else
        {
            artistas = await _context.Artista
                .AsTracking()
                .Where(a => idsUnicos.Contains(a.IdArtista))
                .ToListAsync();

            if (artistas.Count != idsUnicos.Count)
            {
                ModelState.AddModelError(
                    "ArtistasSelecionados",
                    "Um ou mais artistas selecionados são inválidos."
                );
            }
        }


        // Retornar formulário caso existam erros

        var musicas = await ValidarMusicas(model.MusicasSelecionadas, id);

        if (!ModelState.IsValid)
        {
            model.ArtistasDisponiveis = await _context.Artista
                .AsNoTracking()
                .OrderBy(a => a.Nome)
                .ToListAsync();

            model.MusicasDisponiveis = await BuscarMusicasDisponiveis(id);
            return View(model);
        }


        // Atualizar informações do álbum

        album.TituloAlbum = model.TituloAlbum;

        album.DataLancamento = model.DataLancamento!.Value;


        // Atualizar relacionamento com artistas

        var artistasRemovidos = album.IdArtista
            .Where(a => !idsUnicos.Contains(a.IdArtista))
            .ToList();

        foreach (var artista in artistasRemovidos)
        {
            album.IdArtista.Remove(artista);
        }

        foreach (var artista in artistas)
        {
            if (!album.IdArtista.Any(a =>
                a.IdArtista == artista.IdArtista))
            {
                album.IdArtista.Add(artista);
            }
        }


        // Atualizar as faixas sem excluir músicas do catálogo
        var idsMusicas = musicas.Select(m => m.IdMusica).ToList();
        foreach (var musica in album.Musica.Where(m => !idsMusicas.Contains(m.IdMusica)).ToList())
        {
            album.Musica.Remove(musica);
            musica.IdAlbum = null;
        }
        foreach (var musica in musicas)
        {
            if (!album.Musica.Any(m => m.IdMusica == musica.IdMusica))
                album.Musica.Add(musica);
        }

        // Atualizar capa somente se uma nova for selecionada

        string? caminhoNovaFoto = null;

        try
        {
            if (model.Foto != null)
            {
                var pasta = Path.Combine(
                    _environment.WebRootPath,
                    "imgs",
                    "albuns"
                );

                Directory.CreateDirectory(pasta);

                var extensaoArquivo = Path.GetExtension(
                    model.Foto.FileName
                ).ToLowerInvariant();

                var nomeArquivo =
                    Guid.NewGuid().ToString() + extensaoArquivo;

                caminhoNovaFoto = Path.Combine(pasta, nomeArquivo);

                using (var stream = new FileStream(
                    caminhoNovaFoto,
                    FileMode.CreateNew))
                {
                    await model.Foto.CopyToAsync(stream);
                }

                album.ImagemAlbum =
                    "/imgs/albuns/" + nomeArquivo;
            }


            // Salvar alterações

            await _context.SaveChangesAsync();
        }
        catch (Exception ex) when (
            ex is DbUpdateException ||
            ex is IOException ||
            ex is UnauthorizedAccessException)
        {
            if (caminhoNovaFoto != null)
            {
                try
                {
                    System.IO.File.Delete(caminhoNovaFoto);
                }
                catch (IOException)
                {
                }
                catch (UnauthorizedAccessException)
                {
                }
            }

            ModelState.AddModelError(
                string.Empty,
                "Não foi possível salvar as alterações do álbum."
            );

            model.ArtistasDisponiveis = await _context.Artista
                .AsNoTracking()
                .OrderBy(a => a.Nome)
                .ToListAsync();

            model.MusicasDisponiveis = await BuscarMusicasDisponiveis(id);
            return View(model);
        }


        // Mensagem de sucesso

        TempData["Sucesso"] = "Álbum atualizado com sucesso!";


        // Redirecionar para a página do álbum

        return RedirectToAction(
            nameof(Index),
            new { id = album.IdAlbum }
        );
    }


    // =====================================
    // EXCLUIR ÁLBUM - POST
    // =====================================

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Excluir(int id)
    {
        var album = await _context.Album
            .AsTracking()
            .Include(a => a.Musica)
            .Include(a => a.IdArtista)
            .Include(a => a.FavoritoAlbum)
            .FirstOrDefaultAsync(a => a.IdAlbum == id);

        if (album == null)
        {
            return NotFound();
        }


        // Desvincular as faixas sem excluir músicas do catálogo
        foreach (var musica in album.Musica.ToList())
        {
            album.Musica.Remove(musica);
            musica.IdAlbum = null;
        }


        // Remover relacionamentos com favoritos

        _context.FavoritoAlbum.RemoveRange(
            album.FavoritoAlbum
        );


        // Remover relacionamentos com artistas

        album.IdArtista.Clear();


        // Excluir álbum

        _context.Album.Remove(album);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            TempData["Erro"] =
                "Não foi possível excluir o álbum.";

            return RedirectToAction(
                nameof(Editar),
                new { id }
            );
        }

        TempData["Sucesso"] = "Álbum excluído com sucesso!";

        return RedirectToAction("Explore", "Home");
    }


    // =====================================
    // FAVORITAR E DESFAVORITAR ÁLBUM
    // =====================================

    [Authorize(Roles = "Ouvinte")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleFavorito(int idAlbum)
    {
        var userIdStr = User.FindFirstValue(
            ClaimTypes.NameIdentifier
        );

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
