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

        // Buscar músicas favoritas do ouvinte

        var musicasFavoritas = new List<int>();

        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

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


    // =====================================
    // CADASTRAR MÚSICA - GET
    // =====================================

    // GET: /Musica/Cadastrar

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

    // POST: /Musica/Cadastrar

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cadastrar(CadastrarMusicaViewModel model)
    {
        // Validar duração.
        if (model.DuracaoMinutos == 0 &&
            model.DuracaoSegundosParte == 0)
        {
            ModelState.AddModelError(
                "DuracaoMinutos",
                "A duração da música deve ser maior que zero."
            );
        }

        // Validar imagem.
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

        // Validar arquivo de áudio.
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

        // Validar artistas selecionados.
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

        // Validar gêneros selecionados.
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

        // Validar álbum, caso tenha sido selecionado.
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

        // Retornar ao formulário caso existam erros.
        if (!ModelState.IsValid)
        {
            await CarregarDadosCadastro(model);

            return View(model);
        }

        // Criar pastas para os arquivos.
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

        // Salvar imagem.
        var extensaoFoto = Path.GetExtension(model.Foto!.FileName)
            .ToLowerInvariant();

        var nomeImagem = Guid.NewGuid().ToString() + extensaoFoto;
        var caminhoImagem = Path.Combine(pastaImagens, nomeImagem);

        using (var stream = new FileStream(caminhoImagem, FileMode.Create))
        {
            await model.Foto.CopyToAsync(stream);
        }

        // Salvar áudio.
        var nomeAudio = Guid.NewGuid().ToString() + ".mp3";
        var caminhoAudio = Path.Combine(pastaAudios, nomeAudio);

        using (var stream = new FileStream(caminhoAudio, FileMode.Create))
        {
            await model.ArquivoAudio!.CopyToAsync(stream);
        }

        // Buscar artistas selecionados.
        var artistas = await _context.Artista
            .Where(a => model.ArtistasSelecionados.Contains(a.IdArtista))
            .ToListAsync();

        // Buscar gêneros selecionados.
        var generos = await _context.GeneroMusical
            .Where(g => model.GenerosSelecionados.Contains(g.IdGeneroMusical))
            .ToListAsync();

        // Criar música.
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

        // Associar artistas.
        foreach (var artista in artistas)
        {
            musica.IdArtista.Add(artista);
        }

        // Associar gêneros.
        foreach (var genero in generos)
        {
            musica.IdGeneroMusical.Add(genero);
        }

        _context.Musica.Add(musica);

        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Música cadastrada com sucesso!";

        return RedirectToAction(nameof(Index), new { id = musica.IdMusica });
    }


    // =====================================
    // CARREGAR DADOS DO CADASTRO
    // =====================================

    private async Task CarregarDadosCadastro(CadastrarMusicaViewModel model)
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
}
