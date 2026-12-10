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

    public ArtistaController(AppDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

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

        // Fallback: enquanto o banco estiver vazio, exibe o perfil padrão do protótipo
        if (artista == null)
        {
            var vmPadrao = new ArtistaViewModel
            {
                IdArtista = 0,
                Nome = "Matuê",
                ImagemArtista = "imgs/artistas-matuezao.png",
                GeneroPrincipal = "Trap",
                TotalInscritos = 9999,
                UsuarioInscrito = false,
                AlbunsPrincipais = new List<AlbumCardViewModel>
                {
                    new() { IdAlbum = 0, TituloAlbum = "Xtranho", ImagemAlbum = "imgs/musica_recomenda-Backstage.png", NomesArtistas = "Matuê" },
                    new() { IdAlbum = 0, TituloAlbum = "333", ImagemAlbum = "imgs/Capa_do_álbum_333.png", NomesArtistas = "Matuê" },
                    new() { IdAlbum = 0, TituloAlbum = "Maquina do tempo", ImagemAlbum = "imgs/Capa_do_álbum_Máquina_do_Tempo 1.png", NomesArtistas = "Matuê" }
                },
                MusicasPrincipais = new List<ArtistaMusicaItemViewModel>
                {
                    new() { IdMusica = 0, Numero = 1, NomeMusica = "Gorilla Roxo", ImagemMusica = "imgs/Capa_do_álbum_Máquina_do_Tempo 1.png", NomesArtistas = "Matuê", Duracao = "2:45", ArquivoMusica = "" },
                    new() { IdMusica = 0, Numero = 2, NomeMusica = "Máquina do Tempo", ImagemMusica = "imgs/Capa_do_álbum_Máquina_do_Tempo 1.png", NomesArtistas = "Matuê", Duracao = "3:50", ArquivoMusica = "" },
                    new() { IdMusica = 0, Numero = 3, NomeMusica = "Backstage", ImagemMusica = "imgs/musica_recomenda-Backstage.png", NomesArtistas = "Matuê", Duracao = "4:14", ArquivoMusica = "" }
                }
            };

            return View(vmPadrao);
        }

        bool usuarioInscrito = false;
        var musicasFavoritas = new List<int>();

        if (User.IsInRole("Ouvinte"))
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);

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

        var generoPrincipal = artista.IdGeneroMusical.Any()
            ? string.Join(", ", artista.IdGeneroMusical.Select(g => g.Nome))
            : "Artista";

        var albuns = artista.IdAlbum
            .OrderByDescending(al => al.DataLancamento)
            .Select(al => new AlbumCardViewModel
            {
                IdAlbum = al.IdAlbum,
                TituloAlbum = al.TituloAlbum,

                ImagemAlbum = string.IsNullOrEmpty(al.ImagemAlbum)
                    ? "imgs/album-padrao.png"
                    : al.ImagemAlbum,

                NomesArtistas = string.Join(", ", al.IdArtista.Select(a => a.Nome)),

                Artistas = al.IdArtista.Select(a => new ArtistaViewModel
                {
                    IdArtista = a.IdArtista,
                    Nome = a.Nome
                }).ToList()
            })
            .ToList();

        var musicas = artista.IdMusica
            .OrderBy(m => m.IdMusica)
            .Select((m, i) => new ArtistaMusicaItemViewModel
            {
                IdMusica = m.IdMusica,
                Numero = i + 1,
                NomeMusica = m.NomeMusica,

                ImagemMusica = string.IsNullOrEmpty(m.ImagemMusica)
                    ? "imgs/musica-padrao.png"
                    : m.ImagemMusica,

                NomesArtistas = string.Join(", ", m.IdArtista.Select(a => a.Nome)),

                Artistas = m.IdArtista.Select(a => new ArtistaViewModel
                {
                    IdArtista = a.IdArtista,
                    Nome = a.Nome
                }).ToList(),

                Duracao = DuracaoHelper.Musica(m.DuracaoSegundos),
                ArquivoMusica = m.ArquivoMusica ?? string.Empty,
                EhFavorita = musicasFavoritas.Contains(m.IdMusica)
            })
            .ToList();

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

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    public async Task<IActionResult> Cadastrar(CadastrarArtistaViewModel model)
    {
        // Validação da foto
        if (model.Foto == null || model.Foto.Length == 0)
        {
            ModelState.AddModelError("Foto", "Selecione uma foto para o artista.");
        }
        else
        {
            var extensao = Path.GetExtension(model.Foto.FileName).ToLower();

            string[] extensoesPermitidas = { ".jpg", ".jpeg", ".png", ".webp" };

            if (!extensoesPermitidas.Contains(extensao))
            {
                ModelState.AddModelError("Foto", "Formato de imagem inválido. Use JPG, PNG ou WEBP.");
            }
        }

        // Validar gênero selecionado
        if (model.GeneroSelecionado.HasValue)
        {
            bool generoExiste = await _context.GeneroMusical
                .AnyAsync(g => g.IdGeneroMusical == model.GeneroSelecionado.Value);

            if (!generoExiste)
            {
                ModelState.AddModelError(
                    "GeneroSelecionado",
                    "O gênero selecionado é inválido."
                );
            }
        }

        if (!ModelState.IsValid)
        {
            model.GenerosDisponiveis = await _context.GeneroMusical
                .AsNoTracking()
                .OrderBy(g => g.Nome)
                .ToListAsync();

            return View(model);
        }

        // Salvar foto
        var pasta = Path.Combine(_environment.WebRootPath, "imgs", "artistas");
        Directory.CreateDirectory(pasta);

        var extensaoArquivo = Path.GetExtension(model.Foto!.FileName).ToLower();
        var nomeArquivo = Guid.NewGuid().ToString() + extensaoArquivo;
        var caminho = Path.Combine(pasta, nomeArquivo);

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

        // Associar gênero ao artista
        var genero = await _context.GeneroMusical
            .FirstOrDefaultAsync(g => g.IdGeneroMusical == model.GeneroSelecionado);

        if (genero != null)
        {
            artista.IdGeneroMusical.Add(genero);
        }

        _context.Artista.Add(artista);
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Artista cadastrado com sucesso!";

        return RedirectToAction(nameof(Index), new { id = artista.IdArtista });
    }

    [Authorize(Roles = "Ouvinte")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleFavorito(int idArtista)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);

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

        var artistaExiste = await _context.Artista
            .AnyAsync(a => a.IdArtista == idArtista);

        if (!artistaExiste)
        {
            return NotFound();
        }

        var favorito = await _context.FavoritoArtista
            .FirstOrDefaultAsync(fa =>
                fa.IdOuvinte == ouvinte.IdOuvinte &&
                fa.IdArtista == idArtista);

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

        var totalInscritos = await _context.FavoritoArtista
            .CountAsync(fa => fa.IdArtista == idArtista);

        return Ok(new
        {
            favoritada = favorito == null,
            totalInscritos = totalInscritos
        });
    }
}