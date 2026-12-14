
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


    // =====================================
    // EXIBIÇÃO DA MÚSICA
    // =====================================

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

        // Buscar músicas favoritas do ouvinte

        var musicasFavoritas = new List<int>();

        var userIdClaim = User.FindFirstValue(
            ClaimTypes.NameIdentifier
        );

        if (User.IsInRole("Ouvinte") &&
            int.TryParse(userIdClaim, out int idUsuario))
        {
            var ouvinte = await _context.Ouvinte
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.IdUsuario == idUsuario);

            if (ouvinte != null)
            {
                musicasFavoritas = await _context.FavoritoMusica
                    .AsNoTracking()
                    .Where(fm => fm.IdOuvinte == ouvinte.IdOuvinte)
                    .Select(fm => fm.IdMusica)
                    .ToListAsync();
            }
        }

        bool ehFavorita = musicasFavoritas.Contains(id);


        // Buscar artistas e gêneros da música atual

        var idsArtistas = musica.IdArtista
            .Select(a => a.IdArtista)
            .ToList();

        var idsGeneros = musica.IdGeneroMusical
            .Select(g => g.IdGeneroMusical)
            .ToList();


        // Consulta de músicas disponíveis

        var consultaMusicas = _context.Musica
            .AsNoTracking()
            .Include(m => m.IdArtista)
            .Where(m => m.IdMusica != id);


        // Buscar outras músicas dos mesmos artistas

        var outrasDoArtista = await consultaMusicas
            .Where(m => m.IdArtista.Any(a =>
                idsArtistas.Contains(a.IdArtista)))
            .OrderByDescending(m =>
                musica.IdAlbum.HasValue && m.IdAlbum == musica.IdAlbum)
            .ThenByDescending(m =>
                musicasFavoritas.Contains(m.IdMusica))
            .ThenByDescending(m => m.DataLancamento)
            .Take(8)
            .ToListAsync();

        var idsOutrasDoArtista = outrasDoArtista
            .Select(m => m.IdMusica)
            .ToList();


        // Buscar recomendações de gêneros semelhantes

        var recomendacoes = await consultaMusicas
            .Where(m => !idsOutrasDoArtista.Contains(m.IdMusica))
            .Where(m =>
                m.IdGeneroMusical.Any(g =>
                    idsGeneros.Contains(g.IdGeneroMusical)) ||
                (musica.IdAlbum.HasValue && m.IdAlbum == musica.IdAlbum))
            .OrderByDescending(m =>
                m.IdGeneroMusical.Count(g =>
                    idsGeneros.Contains(g.IdGeneroMusical)))
            .ThenByDescending(m =>
                musicasFavoritas.Contains(m.IdMusica))
            .ThenBy(m => Guid.NewGuid())
            .Take(8)
            .ToListAsync();


        // Montar ViewModel

        var viewModel = new MusicaViewModel
        {
            IdMusica = musica.IdMusica,

            NomeMusica = musica.NomeMusica,

            ImagemMusica = musica.ImagemMusica,

            ArquivoMusica = musica.ArquivoMusica,

            AnoLancamento = musica.DataLancamento.Year,

            DataLancamentoFormatada =
                musica.DataLancamento.ToString("dd/MM/yyyy"),

            DuracaoFormatada =
                DuracaoHelper.Musica(musica.DuracaoSegundos),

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
                .ToList(),

            Recomendacoes = recomendacoes.Select(m => new MusicaCardViewModel
            {
                IdMusica = m.IdMusica,

                NomeMusica = m.NomeMusica,

                ImagemMusica = m.ImagemMusica,

                ArquivoMusica = m.ArquivoMusica,

                NomesArtistas = string.Join(", ",
                    m.IdArtista.Select(a => a.Nome)),

                Artistas = m.IdArtista.Select(a => new ArtistaViewModel
                {
                    IdArtista = a.IdArtista,

                    Nome = a.Nome

                }).ToList()

            }).ToList(),

            OutrasDoArtista = outrasDoArtista.Select(m => new MusicaCardViewModel
            {
                IdMusica = m.IdMusica,

                NomeMusica = m.NomeMusica,

                ImagemMusica = m.ImagemMusica,

                ArquivoMusica = m.ArquivoMusica,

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


    // =====================================
    // FAVORITAR E DESFAVORITAR MÚSICA
    // =====================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleFavorito(int idMusica)
    {
        var userIdClaim = User.FindFirstValue(
            ClaimTypes.NameIdentifier
        );

        if (!User.IsInRole("Ouvinte") ||
            !int.TryParse(userIdClaim, out int idUsuario))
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


    // =====================================
    // CADASTRAR MÚSICA - GET
    // =====================================

    [Authorize(Roles = "Administrador")]
    [HttpGet]
    public async Task<IActionResult> Cadastrar()
    {
        var model = new CadastrarMusicaViewModel();

        await CarregarDadosCadastro(model);

        return View(model);
    }


    // =====================================
    // CADASTRAR MÚSICA - POST
    // =====================================

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cadastrar(
        CadastrarMusicaViewModel model)
    {
        // Validar duração

        if (model.DuracaoMinutos == 0 &&
            model.DuracaoSegundosParte == 0)
        {
            ModelState.AddModelError(
                "DuracaoMinutos",
                "A duração da música deve ser maior que zero."
            );
        }


        // Validar imagem

        if (model.Foto == null || model.Foto.Length == 0)
        {
            ModelState.AddModelError(
                "Foto",
                "Selecione uma imagem para a música."
            );
        }
        else
        {
            var extensaoImagem = Path.GetExtension(model.Foto.FileName)
                .ToLowerInvariant();

            string[] extensoesImagemPermitidas =
            {
                ".jpg", ".jpeg", ".png", ".webp"
            };

            if (!extensoesImagemPermitidas.Contains(extensaoImagem))
            {
                ModelState.AddModelError(
                    "Foto",
                    "Formato de imagem inválido. Use JPG, PNG ou WEBP."
                );
            }
        }


        // Validar arquivo de áudio

        if (model.ArquivoAudio == null || model.ArquivoAudio.Length == 0)
        {
            ModelState.AddModelError(
                "ArquivoAudio",
                "Selecione o arquivo de áudio da música."
            );
        }
        else
        {
            var extensaoAudio = Path.GetExtension(model.ArquivoAudio.FileName)
                .ToLowerInvariant();

            if (extensaoAudio != ".mp3")
            {
                ModelState.AddModelError(
                    "ArquivoAudio",
                    "Formato de áudio inválido. Envie um arquivo MP3."
                );
            }
        }


        // Validar artistas selecionados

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
            var idsArtistas = model.ArtistasSelecionados
                .Distinct()
                .ToList();

            var quantidadeArtistas = await _context.Artista
                .CountAsync(a => idsArtistas.Contains(a.IdArtista));

            if (quantidadeArtistas != idsArtistas.Count)
            {
                ModelState.AddModelError(
                    "ArtistasSelecionados",
                    "Um ou mais artistas selecionados são inválidos."
                );
            }
        }


        // Validar gêneros selecionados

        if (model.GenerosSelecionados == null ||
            !model.GenerosSelecionados.Any())
        {
            ModelState.AddModelError(
                "GenerosSelecionados",
                "Selecione pelo menos um gênero musical."
            );
        }
        else
        {
            var idsGeneros = model.GenerosSelecionados
                .Distinct()
                .ToList();

            var quantidadeGeneros = await _context.GeneroMusical
                .CountAsync(g => idsGeneros.Contains(g.IdGeneroMusical));

            if (quantidadeGeneros != idsGeneros.Count)
            {
                ModelState.AddModelError(
                    "GenerosSelecionados",
                    "Um ou mais gêneros selecionados são inválidos."
                );
            }
        }


        // Validar álbum

        if (model.IdAlbumSelecionado.HasValue)
        {
            var albumExiste = await _context.Album
                .AnyAsync(a => a.IdAlbum == model.IdAlbumSelecionado.Value);

            if (!albumExiste)
            {
                ModelState.AddModelError(
                    "IdAlbumSelecionado",
                    "O álbum selecionado é inválido."
                );
            }
        }


        // Retornar formulário com erros

        if (!ModelState.IsValid)
        {
            await CarregarDadosCadastro(model);

            return View(model);
        }


        // Criar pastas para os arquivos

        var pastaImagens = Path.Combine(
            _environment.WebRootPath,
            "imgs",
            "musicas"
        );

        var pastaAudios = Path.Combine(
            _environment.WebRootPath,
            "audios",
            "musicas"
        );

        Directory.CreateDirectory(pastaImagens);
        Directory.CreateDirectory(pastaAudios);


        // Salvar imagem

        var extensaoFoto = Path.GetExtension(model.Foto!.FileName)
            .ToLowerInvariant();

        var nomeImagem = Guid.NewGuid().ToString() + extensaoFoto;

        var caminhoImagem = Path.Combine(pastaImagens, nomeImagem);

        using (var stream = new FileStream(
            caminhoImagem,
            FileMode.Create))
        {
            await model.Foto.CopyToAsync(stream);
        }


        // Salvar áudio

        var nomeAudio = Guid.NewGuid().ToString() + ".mp3";

        var caminhoAudio = Path.Combine(pastaAudios, nomeAudio);

        using (var stream = new FileStream(
            caminhoAudio,
            FileMode.Create))
        {
            await model.ArquivoAudio!.CopyToAsync(stream);
        }


        // Buscar artistas selecionados

        var artistas = await _context.Artista
            .Where(a => model.ArtistasSelecionados.Contains(a.IdArtista))
            .ToListAsync();


        // Buscar gêneros selecionados

        var generos = await _context.GeneroMusical
            .Where(g => model.GenerosSelecionados.Contains(g.IdGeneroMusical))
            .ToListAsync();


        // Criar música

        var musica = new Musica
        {
            NomeMusica = model.NomeMusica,

            DataLancamento = model.DataLancamento!.Value,

            DuracaoSegundos =
                (model.DuracaoMinutos * 60) + model.DuracaoSegundosParte,

            ImagemMusica = "/imgs/musicas/" + nomeImagem,

            ArquivoMusica = "/audios/musicas/" + nomeAudio,

            IdAlbum = model.IdAlbumSelecionado
        };


        // Associar artistas

        foreach (var artista in artistas)
        {
            musica.IdArtista.Add(artista);
        }


        // Associar gêneros

        foreach (var genero in generos)
        {
            musica.IdGeneroMusical.Add(genero);
        }

        _context.Musica.Add(musica);

        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Música cadastrada com sucesso!";

        return RedirectToAction(
            nameof(Index),
            new { id = musica.IdMusica }
        );
    }


    // =====================================
    // EDITAR MÚSICA - GET
    // =====================================

    [Authorize(Roles = "Administrador")]
    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var musica = await _context.Musica
            .AsNoTracking()
            .Include(m => m.IdArtista)
            .Include(m => m.IdGeneroMusical)
            .FirstOrDefaultAsync(m => m.IdMusica == id);

        if (musica == null)
        {
            return NotFound();
        }


        // Preencher formulário com os dados atuais

        var model = new EditarMusicaViewModel
        {
            IdMusica = musica.IdMusica,

            NomeMusica = musica.NomeMusica,

            DataLancamento = musica.DataLancamento,

            ImagemAtual = musica.ImagemMusica,

            AudioAtual = musica.ArquivoMusica,

            DuracaoAtualSegundos = musica.DuracaoSegundos,

            DuracaoMinutos = musica.DuracaoSegundos / 60,

            DuracaoSegundosParte = musica.DuracaoSegundos % 60,

            IdAlbumSelecionado = musica.IdAlbum,

            ArtistasSelecionados = musica.IdArtista
                .Select(a => a.IdArtista)
                .ToList(),

            GenerosSelecionados = musica.IdGeneroMusical
                .Select(g => g.IdGeneroMusical)
                .ToList()
        };

        await CarregarDadosEdicao(model);

        return View(model);
    }


    // =====================================
    // EDITAR MÚSICA - POST
    // =====================================

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(
        int id,
        EditarMusicaViewModel model)
    {
        if (id != model.IdMusica)
        {
            return BadRequest();
        }


        // Buscar música

        var musica = await _context.Musica
            .AsTracking()
            .Include(m => m.IdArtista)
            .Include(m => m.IdGeneroMusical)
            .FirstOrDefaultAsync(m => m.IdMusica == id);

        if (musica == null)
        {
            return NotFound();
        }


        // Recuperar arquivos atuais diretamente do banco

        model.ImagemAtual = musica.ImagemMusica;

        model.AudioAtual = musica.ArquivoMusica;

        model.DuracaoAtualSegundos = musica.DuracaoSegundos;


        // =====================================
        // VALIDAR NOVA IMAGEM
        // =====================================

        if (model.Foto != null)
        {
            var extensao = Path.GetExtension(model.Foto.FileName)
                .ToLowerInvariant();

            string[] extensoesPermitidas =
            {
                ".jpg", ".jpeg", ".png", ".webp"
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


        // =====================================
        // VALIDAR NOVO ARQUIVO DE ÁUDIO
        // =====================================

        if (model.ArquivoAudio != null)
        {
            var extensao = Path.GetExtension(
                model.ArquivoAudio.FileName
            ).ToLowerInvariant();

            if (model.ArquivoAudio.Length == 0 ||
                extensao != ".mp3")
            {
                ModelState.AddModelError(
                    "ArquivoAudio",
                    "Selecione um arquivo MP3 válido."
                );
            }

            if (model.DuracaoMinutos == 0 &&
                model.DuracaoSegundosParte == 0)
            {
                ModelState.AddModelError(
                    "DuracaoMinutos",
                    "A duração da música deve ser maior que zero."
                );
            }
        }
        else
        {
            // Manter a duração original caso o áudio não seja alterado

            model.DuracaoMinutos = musica.DuracaoSegundos / 60;

            model.DuracaoSegundosParte = musica.DuracaoSegundos % 60;

            ModelState.Remove(nameof(model.DuracaoMinutos));

            ModelState.Remove(nameof(model.DuracaoSegundosParte));
        }


        // =====================================
        // VALIDAR ARTISTAS
        // =====================================

        var idsArtistas = model.ArtistasSelecionados?
            .Distinct()
            .ToList() ?? new List<int>();

        var artistas = new List<Artista>();

        if (!idsArtistas.Any())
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
                .Where(a => idsArtistas.Contains(a.IdArtista))
                .ToListAsync();

            if (artistas.Count != idsArtistas.Count)
            {
                ModelState.AddModelError(
                    "ArtistasSelecionados",
                    "Um ou mais artistas selecionados são inválidos."
                );
            }
        }


        // =====================================
        // VALIDAR GÊNEROS
        // =====================================

        var idsGeneros = model.GenerosSelecionados?
            .Distinct()
            .ToList() ?? new List<int>();

        var generos = new List<GeneroMusical>();

        if (!idsGeneros.Any())
        {
            ModelState.AddModelError(
                "GenerosSelecionados",
                "Selecione pelo menos um gênero musical."
            );
        }
        else
        {
            generos = await _context.GeneroMusical
                .AsTracking()
                .Where(g => idsGeneros.Contains(g.IdGeneroMusical))
                .ToListAsync();

            if (generos.Count != idsGeneros.Count)
            {
                ModelState.AddModelError(
                    "GenerosSelecionados",
                    "Um ou mais gêneros selecionados são inválidos."
                );
            }
        }


        // =====================================
        // VALIDAR ÁLBUM
        // =====================================

        if (model.IdAlbumSelecionado.HasValue)
        {
            var albumExiste = await _context.Album
                .AnyAsync(a =>
                    a.IdAlbum == model.IdAlbumSelecionado.Value);

            if (!albumExiste)
            {
                ModelState.AddModelError(
                    "IdAlbumSelecionado",
                    "O álbum selecionado é inválido."
                );
            }
        }


        // Impedir que o álbum atual fique sem músicas

        if (musica.IdAlbum.HasValue &&
            musica.IdAlbum != model.IdAlbumSelecionado &&
            !await _context.Musica.AnyAsync(m =>
                m.IdAlbum == musica.IdAlbum && m.IdMusica != id))
        {
            ModelState.AddModelError(
                "IdAlbumSelecionado",
                "Esta é a última música do álbum. Adicione outra faixa antes de desvinculá-la ou transferi-la."
            );
        }


        // =====================================
        // RETORNAR FORMULÁRIO COM ERROS
        // =====================================

        if (!ModelState.IsValid)
        {
            model.ArtistasSelecionados = idsArtistas;

            model.GenerosSelecionados = idsGeneros;

            await CarregarDadosEdicao(model);

            return View(model);
        }


        // =====================================
        // ATUALIZAR INFORMAÇÕES
        // =====================================

        musica.NomeMusica = model.NomeMusica;

        musica.DataLancamento = model.DataLancamento!.Value;

        musica.IdAlbum = model.IdAlbumSelecionado;


        // =====================================
        // ATUALIZAR ARTISTAS
        // =====================================

        var artistasRemovidos = musica.IdArtista
            .Where(a => !idsArtistas.Contains(a.IdArtista))
            .ToList();

        foreach (var artista in artistasRemovidos)
        {
            musica.IdArtista.Remove(artista);
        }

        foreach (var artista in artistas)
        {
            if (!musica.IdArtista.Any(a =>
                a.IdArtista == artista.IdArtista))
            {
                musica.IdArtista.Add(artista);
            }
        }


        // =====================================
        // ATUALIZAR GÊNEROS
        // =====================================

        var generosRemovidos = musica.IdGeneroMusical
            .Where(g => !idsGeneros.Contains(g.IdGeneroMusical))
            .ToList();

        foreach (var genero in generosRemovidos)
        {
            musica.IdGeneroMusical.Remove(genero);
        }

        foreach (var genero in generos)
        {
            if (!musica.IdGeneroMusical.Any(g =>
                g.IdGeneroMusical == genero.IdGeneroMusical))
            {
                musica.IdGeneroMusical.Add(genero);
            }
        }


        // =====================================
        // ATUALIZAR IMAGEM E ÁUDIO
        // =====================================

        string? caminhoNovaFoto = null;

        string? caminhoNovoAudio = null;

        try
        {
            // Atualizar imagem somente se uma nova for selecionada

            if (model.Foto != null)
            {
                var pastaImagens = Path.Combine(
                    _environment.WebRootPath,
                    "imgs",
                    "musicas"
                );

                Directory.CreateDirectory(pastaImagens);

                var extensaoFoto = Path.GetExtension(
                    model.Foto.FileName
                ).ToLowerInvariant();

                var nomeImagem =
                    Guid.NewGuid().ToString() + extensaoFoto;

                caminhoNovaFoto = Path.Combine(
                    pastaImagens,
                    nomeImagem
                );

                using (var stream = new FileStream(
                    caminhoNovaFoto,
                    FileMode.CreateNew))
                {
                    await model.Foto.CopyToAsync(stream);
                }

                musica.ImagemMusica =
                    "/imgs/musicas/" + nomeImagem;
            }


            // Atualizar áudio somente se um novo for selecionado

            if (model.ArquivoAudio != null)
            {
                var pastaAudios = Path.Combine(
                    _environment.WebRootPath,
                    "audios",
                    "musicas"
                );

                Directory.CreateDirectory(pastaAudios);

                var nomeAudio =
                    Guid.NewGuid().ToString() + ".mp3";

                caminhoNovoAudio = Path.Combine(
                    pastaAudios,
                    nomeAudio
                );

                using (var stream = new FileStream(
                    caminhoNovoAudio,
                    FileMode.CreateNew))
                {
                    await model.ArquivoAudio.CopyToAsync(stream);
                }

                musica.ArquivoMusica =
                    "/audios/musicas/" + nomeAudio;


                // Atualizar duração somente quando trocar o áudio

                musica.DuracaoSegundos =
                    (model.DuracaoMinutos * 60) +
                    model.DuracaoSegundosParte;
            }


            // Salvar alterações

            await _context.SaveChangesAsync();
        }
        catch (Exception ex) when (
            ex is DbUpdateException ||
            ex is IOException ||
            ex is UnauthorizedAccessException)
        {
            RemoverArquivoTemporario(caminhoNovaFoto);

            RemoverArquivoTemporario(caminhoNovoAudio);

            ModelState.AddModelError(
                string.Empty,
                "Não foi possível salvar as alterações da música."
            );

            await CarregarDadosEdicao(model);

            return View(model);
        }


        // Mensagem de sucesso

        TempData["Sucesso"] =
            "Música atualizada com sucesso!";

        return RedirectToAction(
            nameof(Index),
            new { id = musica.IdMusica }
        );
    }


    // =====================================
    // EXCLUIR MÚSICA - POST
    // =====================================

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Excluir(int id)
    {
        var musica = await _context.Musica
            .AsTracking()
            .Include(m => m.IdArtista)
            .Include(m => m.IdGeneroMusical)
            .Include(m => m.IdEstacao)
            .Include(m => m.IdPlaylist)
            .Include(m => m.FavoritoMusica)
            .FirstOrDefaultAsync(m => m.IdMusica == id);

        if (musica == null)
        {
            return NotFound();
        }


        // Impedir a exclusão da última música de um álbum

        if (musica.IdAlbum.HasValue &&
            !await _context.Musica.AnyAsync(m =>
                m.IdAlbum == musica.IdAlbum && m.IdMusica != id))
        {
            TempData["Erro"] =
                "Esta é a última música do álbum. Adicione outra faixa antes de excluí-la.";

            return RedirectToAction(nameof(Editar), new { id });
        }


        // Remover favoritos

        _context.FavoritoMusica.RemoveRange(
            musica.FavoritoMusica
        );


        // Remover relacionamentos

        musica.IdArtista.Clear();

        musica.IdGeneroMusical.Clear();

        musica.IdEstacao.Clear();

        musica.IdPlaylist.Clear();


        // Excluir somente a música

        _context.Musica.Remove(musica);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            TempData["Erro"] =
                "Não foi possível excluir a música.";

            return RedirectToAction(
                nameof(Editar),
                new { id }
            );
        }

        TempData["Sucesso"] =
            "Música excluída com sucesso!";

        return RedirectToAction("Explore", "Home");
    }


    // =====================================
    // CARREGAR DADOS DO CADASTRO
    // =====================================

    private async Task CarregarDadosCadastro(
        CadastrarMusicaViewModel model)
    {
        model.ArtistasDisponiveis = await _context.Artista
            .AsNoTracking()
            .OrderBy(a => a.Nome)
            .ToListAsync();

        model.GenerosDisponiveis = await _context.GeneroMusical
            .AsNoTracking()
            .OrderBy(g => g.Nome)
            .ToListAsync();

        model.AlbunsDisponiveis = await _context.Album
            .AsNoTracking()
            .OrderBy(a => a.TituloAlbum)
            .ToListAsync();
    }


    // =====================================
    // CARREGAR DADOS DA EDIÇÃO
    // =====================================

    private async Task CarregarDadosEdicao(
        EditarMusicaViewModel model)
    {
        model.ArtistasDisponiveis = await _context.Artista
            .AsNoTracking()
            .OrderBy(a => a.Nome)
            .ToListAsync();

        model.GenerosDisponiveis = await _context.GeneroMusical
            .AsNoTracking()
            .OrderBy(g => g.Nome)
            .ToListAsync();

        model.AlbunsDisponiveis = await _context.Album
            .AsNoTracking()
            .OrderBy(a => a.TituloAlbum)
            .ToListAsync();
    }


    // =====================================
    // REMOVER ARQUIVO EM CASO DE ERRO
    // =====================================

    private void RemoverArquivoTemporario(string? caminho)
    {
        if (string.IsNullOrWhiteSpace(caminho))
        {
            return;
        }

        try
        {
            if (System.IO.File.Exists(caminho))
            {
                System.IO.File.Delete(caminho);
            }
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }
    }
}
