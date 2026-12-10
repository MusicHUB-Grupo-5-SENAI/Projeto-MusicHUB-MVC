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

    // Rota: /Artista/Index/1
    [HttpGet]
    public async Task<IActionResult> Index(int? id)
    {
        var query = _context.Artista
            .AsNoTrackingWithIdentityResolution()
            .Include(a => a.FavoritoArtista)
            .Include(a => a.IdGeneroMusical)
            .Include(a => a.IdAlbum)
                .ThenInclude(al => al.IdArtista)
            .Include(a => a.IdMusica)
                .ThenInclude(m => m.IdArtista)
            .AsQueryable();
            
        var artista = id.HasValue
            ? await query.FirstOrDefaultAsync(a => a.IdArtista == id.Value)
            : await query.FirstOrDefaultAsync();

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
                ImagemAlbum = string.IsNullOrEmpty(al.ImagemAlbum) ? "imgs/album-padrao.png" : al.ImagemAlbum.TrimStart('/'),
                NomesArtistas = al.IdArtista.Any()
                    ? string.Join(", ", al.IdArtista.Select(a => a.Nome))
                    : artista.Nome
            })
            .ToList();

        var musicas = artista.IdMusica
            .OrderBy(m => m.IdMusica)
            .Select((m, i) => new ArtistaMusicaItemViewModel
            {
                IdMusica = m.IdMusica,
                Numero = i + 1,
                NomeMusica = m.NomeMusica,
                ImagemMusica = string.IsNullOrEmpty(m.ImagemMusica) ? "imgs/musica-padrao.png" : m.ImagemMusica.TrimStart('/'),
                NomesArtistas = m.IdArtista.Any()
                    ? string.Join(", ", m.IdArtista.Select(a => a.Nome))
                    : artista.Nome,
                Duracao = DuracaoHelper.Musica(m.DuracaoSegundos),
                ArquivoMusica = m.ArquivoMusica ?? string.Empty
            })
            .ToList();

        var vm = new ArtistaViewModel
        {
            IdArtista = artista.IdArtista,
            Nome = artista.Nome,
            ImagemArtista = string.IsNullOrEmpty(artista.ImagemArtista) ? "imgs/artista-padrao.png" : artista.ImagemArtista.TrimStart('/'),
            GeneroPrincipal = generoPrincipal,
            TotalInscritos = artista.FavoritoArtista.Count,
            UsuarioInscrito = usuarioInscrito,
            AlbunsPrincipais = albuns,
            MusicasPrincipais = musicas
        };

        return View(vm);
    }

    // Rota: /Artista/Cadastrar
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

}