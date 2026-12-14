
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
public class ArtistaController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public ArtistaController(
        AppDbContext context,
        IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }


    // =====================================
    // EXIBIÇÃO DO ARTISTA
    // =====================================

    [HttpGet]
    public async Task<IActionResult> Index(int id)
    {
        var artista = await _context.Artista
            .AsTracking()
            .Include(a => a.FavoritoArtista)
            .Include(a => a.IdGeneroMusical)
            .Include(a => a.IdAlbum)
                .ThenInclude(al => al.IdArtista)
            .Include(a => a.IdMusica)
                .ThenInclude(m => m.IdArtista)
            .FirstOrDefaultAsync(a => a.IdArtista == id);

        if (artista == null)
        {
            return NotFound();
        }

        bool usuarioInscrito = false;

        var musicasFavoritas = new List<int>();

        // Buscar informações do ouvinte

        if (User.IsInRole("Ouvinte"))
        {
            var userIdStr = User.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

            if (int.TryParse(userIdStr, out var idUsuario))
            {
                var ouvinte = await _context.Ouvinte
                    .AsNoTracking()
                    .FirstOrDefaultAsync(o => o.IdUsuario == idUsuario);

                if (ouvinte != null)
                {
                    usuarioInscrito = artista.FavoritoArtista
                        .Any(fa => fa.IdOuvinte == ouvinte.IdOuvinte);

                    musicasFavoritas = await _context.FavoritoMusica
                        .Where(fm => fm.IdOuvinte == ouvinte.IdOuvinte)
                        .Select(fm => fm.IdMusica)
                        .ToListAsync();
                }
            }
        }

        // Buscar gêneros do artista

        var generoPrincipal = artista.IdGeneroMusical.Any()
            ? string.Join(", ",
                artista.IdGeneroMusical.Select(g => g.Nome))
            : "Artista";


        // Buscar todos os álbuns do artista

        var albuns = artista.IdAlbum
            .OrderByDescending(al => al.DataLancamento)
            .ThenByDescending(al => al.IdAlbum)
            .Select(al => new AlbumCardViewModel
            {
                IdAlbum = al.IdAlbum,

                TituloAlbum = al.TituloAlbum,

                ImagemAlbum = string.IsNullOrEmpty(al.ImagemAlbum)
                    ? "imgs/album-padrao.png"
                    : al.ImagemAlbum,

                NomesArtistas = string.Join(", ",
                    al.IdArtista.Select(a => a.Nome)),

                Artistas = al.IdArtista.Select(a => new ArtistaViewModel
                {
                    IdArtista = a.IdArtista,
                    Nome = a.Nome

                }).ToList()

            }).ToList();


        // Buscar as sete últimas músicas cadastradas do artista

        var musicas = artista.IdMusica
            .OrderByDescending(m => m.IdMusica)
            .Take(7)
            .Select((m, i) => new ArtistaMusicaItemViewModel
            {
                IdMusica = m.IdMusica,

                Numero = i + 1,

                NomeMusica = m.NomeMusica,

                ImagemMusica = string.IsNullOrEmpty(m.ImagemMusica)
                    ? "imgs/musica-padrao.png"
                    : m.ImagemMusica,

                NomesArtistas = string.Join(", ",
                    m.IdArtista.Select(a => a.Nome)),

                Artistas = m.IdArtista.Select(a => new ArtistaViewModel
                {
                    IdArtista = a.IdArtista,
                    Nome = a.Nome

                }).ToList(),

                Duracao = DuracaoHelper.Musica(m.DuracaoSegundos),

                ArquivoMusica = m.ArquivoMusica ?? string.Empty,

                EhFavorita = musicasFavoritas.Contains(m.IdMusica)

            }).ToList();


        // Montar ViewModel

        var vm = new ArtistaViewModel
        {
            IdArtista = artista.IdArtista,

            Nome = artista.Nome,

            ImagemArtista = string.IsNullOrEmpty(artista.ImagemArtista)
                ? "imgs/artista-padrao.png"
                : artista.ImagemArtista,

            GeneroPrincipal = generoPrincipal,

            TotalInscritos = artista.FavoritoArtista.Count,

            UsuarioInscrito = usuarioInscrito,

            AlbunsPrincipais = albuns,

            MusicasPrincipais = musicas
        };

        return View(vm);
    }


    // =====================================
    // CADASTRAR ARTISTA - GET
    // =====================================

    [Authorize(Roles = "Administrador")]
    [HttpGet]
    public async Task<IActionResult> Cadastrar()
    {
        var model = new CadastrarArtistaViewModel
        {
            GenerosDisponiveis = await _context.GeneroMusical
                .AsNoTracking()
                .OrderBy(g => g.Nome)
                .ToListAsync()
        };

        return View(model);
    }


    // =====================================
    // CADASTRAR ARTISTA - POST
    // =====================================

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cadastrar(
        CadastrarArtistaViewModel model)
    {
        // Validação da foto

        if (model.Foto == null || model.Foto.Length == 0)
        {
            ModelState.AddModelError(
                "Foto",
                "Selecione uma foto para o artista."
            );
        }
        else
        {
            var extensao = Path.GetExtension(model.Foto.FileName)
                .ToLower();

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


        // Validar gênero selecionado

        GeneroMusical? genero = null;

        if (!model.GeneroSelecionado.HasValue)
        {
            ModelState.AddModelError(
                "GeneroSelecionado",
                "Selecione um gênero musical."
            );
        }
        else
        {
            genero = await _context.GeneroMusical
                .FirstOrDefaultAsync(g =>
                    g.IdGeneroMusical == model.GeneroSelecionado.Value);

            if (genero == null)
            {
                ModelState.AddModelError(
                    "GeneroSelecionado",
                    "O gênero musical selecionado é inválido."
                );
            }
        }


        // Retornar formulário caso existam erros

        if (!ModelState.IsValid)
        {
            model.GenerosDisponiveis = await _context.GeneroMusical
                .AsNoTracking()
                .OrderBy(g => g.Nome)
                .ToListAsync();

            return View(model);
        }


        // Criar pasta para armazenar as imagens

        var pasta = Path.Combine(
            _environment.WebRootPath,
            "imgs",
            "artistas"
        );

        Directory.CreateDirectory(pasta);


        // Gerar nome único para a imagem

        var extensaoArquivo = Path.GetExtension(model.Foto!.FileName)
            .ToLower();

        var nomeArquivo = Guid.NewGuid().ToString() + extensaoArquivo;

        var caminho = Path.Combine(pasta, nomeArquivo);


        // Salvar foto

        using (var stream = new FileStream(caminho, FileMode.Create))
        {
            await model.Foto.CopyToAsync(stream);
        }


        // Criar artista

        var artista = new Artista
        {
            Nome = model.Nome,

            Nacionalidade = model.Nacionalidade,

            ImagemArtista = "/imgs/artistas/" + nomeArquivo
        };


        // Associar apenas um gênero ao artista

        artista.IdGeneroMusical.Add(genero!);


        // Salvar no banco de dados

        _context.Artista.Add(artista);

        await _context.SaveChangesAsync();


        // Mensagem de sucesso

        TempData["Sucesso"] = "Artista cadastrado com sucesso!";


        // Redirecionar para o artista cadastrado

        return RedirectToAction(
            nameof(Index),
            new { id = artista.IdArtista }
        );
    }


    // =====================================
    // EDITAR ARTISTA - GET
    // =====================================

    [Authorize(Roles = "Administrador")]
    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var artista = await _context.Artista
            .AsNoTracking()
            .Include(a => a.IdGeneroMusical)
            .FirstOrDefaultAsync(a => a.IdArtista == id);

        if (artista == null)
        {
            return NotFound();
        }

        var model = new EditarArtistaViewModel
        {
            IdArtista = artista.IdArtista,

            Nome = artista.Nome,

            Nacionalidade = artista.Nacionalidade,

            ImagemAtual = artista.ImagemArtista,

            GeneroSelecionado = artista.IdGeneroMusical
                .Select(g => (int?)g.IdGeneroMusical)
                .FirstOrDefault(),

            GenerosDisponiveis = await _context.GeneroMusical
                .AsNoTracking()
                .OrderBy(g => g.Nome)
                .ToListAsync()
        };

        return View(model);
    }


    // =====================================
    // EDITAR ARTISTA - POST
    // =====================================

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(
        int id,
        EditarArtistaViewModel model)
    {
        if (id != model.IdArtista)
        {
            return BadRequest();
        }


        // Buscar artista

        var artista = await _context.Artista
            .AsTracking()
            .Include(a => a.IdGeneroMusical)
            .FirstOrDefaultAsync(a => a.IdArtista == id);

        if (artista == null)
        {
            return NotFound();
        }

        model.ImagemAtual = artista.ImagemArtista;


        // Validar nova foto, caso selecionada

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


        // Validar gênero musical

        GeneroMusical? genero = null;

        if (!model.GeneroSelecionado.HasValue)
        {
            ModelState.AddModelError(
                "GeneroSelecionado",
                "Selecione um gênero musical."
            );
        }
        else
        {
            genero = await _context.GeneroMusical
                .AsTracking()
                .FirstOrDefaultAsync(g =>
                    g.IdGeneroMusical == model.GeneroSelecionado.Value);

            if (genero == null)
            {
                ModelState.AddModelError(
                    "GeneroSelecionado",
                    "O gênero musical selecionado é inválido."
                );
            }
        }


        // Retornar formulário caso existam erros

        if (!ModelState.IsValid)
        {
            model.GenerosDisponiveis = await _context.GeneroMusical
                .AsNoTracking()
                .OrderBy(g => g.Nome)
                .ToListAsync();

            return View(model);
        }


        // Atualizar informações do artista

        artista.Nome = model.Nome;

        artista.Nacionalidade = model.Nacionalidade;


        // Atualizar gênero musical

        artista.IdGeneroMusical.Clear();

        artista.IdGeneroMusical.Add(genero!);


        // Atualizar foto somente se uma nova for selecionada

        string? caminhoNovaFoto = null;

        try
        {
            if (model.Foto != null)
            {
                var pasta = Path.Combine(
                    _environment.WebRootPath,
                    "imgs",
                    "artistas"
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

                artista.ImagemArtista =
                    "/imgs/artistas/" + nomeArquivo;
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
                "Não foi possível salvar as alterações do artista."
            );

            model.GenerosDisponiveis = await _context.GeneroMusical
                .AsNoTracking()
                .OrderBy(g => g.Nome)
                .ToListAsync();

            return View(model);
        }


        // Mensagem de sucesso

        TempData["Sucesso"] = "Artista atualizado com sucesso!";


        // Redirecionar para a página do artista

        return RedirectToAction(
            nameof(Index),
            new { id = artista.IdArtista }
        );
    }


    // =====================================
    // EXCLUIR ARTISTA - POST
    // =====================================

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Excluir(int id)
    {
        var artista = await _context.Artista
            .AsTracking()
            .Include(a => a.IdAlbum)
            .Include(a => a.IdMusica)
            .Include(a => a.IdGeneroMusical)
            .Include(a => a.FavoritoArtista)
            .FirstOrDefaultAsync(a => a.IdArtista == id);

        if (artista == null)
        {
            return NotFound();
        }


        // Impedir exclusão caso existam conteúdos vinculados

        if (artista.IdAlbum.Any() || artista.IdMusica.Any())
        {
            TempData["Erro"] =
                "Não é possível excluir este artista enquanto ele possuir músicas ou álbuns vinculados.";

            return RedirectToAction(
                nameof(Editar),
                new { id }
            );
        }


        // Remover relacionamentos com favoritos

        _context.FavoritoArtista.RemoveRange(
            artista.FavoritoArtista
        );


        // Remover relacionamento com gênero musical

        artista.IdGeneroMusical.Clear();


        // Excluir artista

        _context.Artista.Remove(artista);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            TempData["Erro"] =
                "Não foi possível excluir o artista.";

            return RedirectToAction(
                nameof(Editar),
                new { id }
            );
        }

        TempData["Sucesso"] = "Artista excluído com sucesso!";

        return RedirectToAction("Explore", "Home");
    }


    // =====================================
    // INSCREVER E DESINSCREVER DO ARTISTA
    // =====================================

    [Authorize(Roles = "Ouvinte")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleFavorito(int idArtista)
    {
        var userIdStr = User.FindFirstValue(
            ClaimTypes.NameIdentifier
        );

        if (!int.TryParse(userIdStr, out var idUsuario))
        {
            return Unauthorized();
        }


        // Buscar ouvinte

        var ouvinte = await _context.Ouvinte
            .FirstOrDefaultAsync(o => o.IdUsuario == idUsuario);

        if (ouvinte == null)
        {
            return NotFound();
        }


        // Verificar se o artista existe

        var artistaExiste = await _context.Artista
            .AnyAsync(a => a.IdArtista == idArtista);

        if (!artistaExiste)
        {
            return NotFound();
        }


        // Verificar se o artista já está nos favoritos

        var favorito = await _context.FavoritoArtista
            .FirstOrDefaultAsync(fa =>
                fa.IdOuvinte == ouvinte.IdOuvinte &&
                fa.IdArtista == idArtista);


        // Inscrever ou desinscrever

        if (favorito == null)
        {
            _context.FavoritoArtista.Add(new FavoritoArtista
            {
                IdOuvinte = ouvinte.IdOuvinte,

                IdArtista = idArtista
            });
        }
        else
        {
            _context.FavoritoArtista.Remove(favorito);
        }

        await _context.SaveChangesAsync();


        // Atualizar quantidade de inscritos

        var totalInscritos = await _context.FavoritoArtista
            .CountAsync(fa => fa.IdArtista == idArtista);


        return Ok(new
        {
            favoritada = favorito == null,

            totalInscritos = totalInscritos
        });
    }
}
