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