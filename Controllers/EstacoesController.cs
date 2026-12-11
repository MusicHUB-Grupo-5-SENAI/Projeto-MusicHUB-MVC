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
public class EstacoesController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public EstacoesController(
        AppDbContext context,
        IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }


    // =====================================
    // EXIBIÇÃO DA ESTAÇÃO
    // =====================================

    public async Task<IActionResult> Index(int? id, int? generoId)
    {
        var ouvinte = User.IsInRole("Ouvinte") &&
            int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out var idUsuario
            )
            ? await _context.Ouvinte.FirstOrDefaultAsync(
                o => o.IdUsuario == idUsuario
            )
            : null;

        var musicasFavoritas = new List<int>();

        if (ouvinte != null)
        {
            musicasFavoritas = await _context.FavoritoMusica
                .Where(f => f.IdOuvinte == ouvinte.IdOuvinte)
                .Select(f => f.IdMusica)
                .ToListAsync();
        }


        // Estação por gênero musical

        if (generoId.HasValue)
        {
            var genero = await _context.GeneroMusical
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    g => g.IdGeneroMusical == generoId.Value
                );

            if (genero == null)
                return NotFound();

            var musicasGenero = await _context.Musica
                .AsNoTracking()
                .Include(m => m.IdArtista)
                .Where(m => m.IdGeneroMusical.Any(
                    g => g.IdGeneroMusical == generoId.Value
                ))
                .OrderBy(m => m.IdMusica)
                .ToListAsync();

            var totalSegundosGenero = musicasGenero
                .Sum(m => m.DuracaoSegundos);

            var vmGenero = new EstacaoViewModel
            {
                Nome = $"Estação {genero.Nome}",

                Imagem = $"{genero.Nome}.png",

                TotalMusicas = musicasGenero.Count,

                DuracaoTotal = DuracaoHelper.Total(totalSegundosGenero),

                Musicas = musicasGenero
                    .Select((m, i) => new MusicaLinhaViewModel
                    {
                        IdMusica = m.IdMusica,

                        EhFavorita = musicasFavoritas
                            .Contains(m.IdMusica),

                        ListaArtistas = m.IdArtista
                            .Select(a => new ArtistaViewModel
                            {
                                IdArtista = a.IdArtista,

                                Nome = a.Nome

                            }).ToList(),

                        Numero = i + 1,

                        Nome = m.NomeMusica,

                        Artistas = m.IdArtista.Any()
                            ? string.Join(", ",
                                m.IdArtista.Select(a => a.Nome))
                            : "Artista desconhecido",

                        Duracao = DuracaoHelper.Musica(m.DuracaoSegundos),

                        ArquivoMusica = m.ArquivoMusica ?? string.Empty,

                        ImagemMusica = string.IsNullOrEmpty(m.ImagemMusica)
                            ? "imgs/musica-padrao.png"
                            : m.ImagemMusica

                    }).ToList()
            };

            return View(vmGenero);
        }


        // Estação cadastrada no banco

        var query = _context.Set<Estacao>()
            .AsTracking()
            .Include(e => e.IdMusica)
                .ThenInclude(m => m.IdArtista)
            .AsQueryable();

        var estacao = id.HasValue
            ? await query.FirstOrDefaultAsync(
                e => e.IdEstacao == id.Value
            )
            : await query.FirstOrDefaultAsync();

        if (estacao == null)
            return NotFound();

        var musicas = estacao.IdMusica
            .OrderBy(m => m.IdMusica)
            .ToList();

        var totalSegundos = musicas
            .Sum(m => m.DuracaoSegundos);

        var imagemLimpa = string.IsNullOrEmpty(
            estacao.ImagemEstacao
        )
            ? "estacao-padrao.png"
            : estacao.ImagemEstacao
                .Replace("imgs/", "")
                .TrimStart('/');

        var vm = new EstacaoViewModel
        {
            IdEstacao = estacao.IdEstacao,

            EhFavorita = ouvinte != null &&
                await _context.Set<FavoritoEstacao>()
                    .AnyAsync(f =>
                        f.IdEstacao == estacao.IdEstacao &&
                        f.IdOuvinte == ouvinte.IdOuvinte
                    ),

            Nome = estacao.NomeEstacao,

            Imagem = imagemLimpa,

            TotalMusicas = musicas.Count,

            DuracaoTotal = DuracaoHelper.Total(
                totalSegundos
            ),

            Musicas = musicas
                .Select((m, i) => new MusicaLinhaViewModel
                {
                    IdMusica = m.IdMusica,

                    EhFavorita = musicasFavoritas
                        .Contains(m.IdMusica),

                    ListaArtistas = m.IdArtista
                        .Select(a => new ArtistaViewModel
                        {
                            IdArtista = a.IdArtista,

                            Nome = a.Nome

                        }).ToList(),

                    Numero = i + 1,

                    Nome = m.NomeMusica,

                    Artistas = m.IdArtista.Any()
                        ? string.Join(", ",
                            m.IdArtista.Select(a => a.Nome))
                        : "Artista desconhecido",

                    Duracao = DuracaoHelper.Musica(m.DuracaoSegundos),

                    ArquivoMusica = m.ArquivoMusica ?? string.Empty,

                    ImagemMusica = string.IsNullOrEmpty(m.ImagemMusica)
                        ? "imgs/musica-padrao.png"
                        : m.ImagemMusica

                }).ToList()
        };

        return View(vm);
    }


    // =====================================
    // CADASTRAR ESTAÇÃO - GET
    // =====================================

    [Authorize(Roles = "Administrador")]
    [HttpGet]
    public async Task<IActionResult> Cadastrar()
    {
        var model = new CadastrarEstacaoViewModel();

        await CarregarDadosCadastro(model);

        return View(model);
    }


    // =====================================
    // CADASTRAR ESTAÇÃO - POST
    // =====================================

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cadastrar(
        CadastrarEstacaoViewModel model)
    {

        // =====================================
        // VALIDAR IMAGEM
        // =====================================

        if (model.Foto == null || model.Foto.Length == 0)
        {
            ModelState.AddModelError(
                "Foto",
                "Selecione uma imagem para a estação."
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


        // =====================================
        // VALIDAR GÊNEROS SELECIONADOS
        // =====================================

        var idsGeneros = model.GenerosSelecionados?
            .Distinct()
            .ToList() ?? new List<int>();

        var generos = new List<GeneroMusical>();

        if (idsGeneros.Count == 0)
        {
            ModelState.AddModelError(
                "GenerosSelecionados",
                "Selecione pelo menos um gênero musical."
            );
        }
        else if (idsGeneros.Count > 2)
        {
            ModelState.AddModelError(
                "GenerosSelecionados",
                "Selecione no máximo dois gêneros musicais."
            );
        }
        else
        {
            generos = await _context.GeneroMusical
                .Where(g =>
                    idsGeneros.Contains(g.IdGeneroMusical)
                )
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
        // VALIDAR MÚSICAS SELECIONADAS
        // =====================================

        var idsMusicas = model.MusicasSelecionadas?
            .Distinct()
            .ToList() ?? new List<int>();

        var musicas = new List<Musica>();

        if (idsMusicas.Count == 0)
        {
            ModelState.AddModelError(
                "MusicasSelecionadas",
                "Selecione pelo menos uma música."
            );
        }
        else
        {
            musicas = await _context.Musica
                .Include(m => m.IdGeneroMusical)
                .Where(m => idsMusicas.Contains(m.IdMusica))
                .ToListAsync();

            if (musicas.Count != idsMusicas.Count)
            {
                ModelState.AddModelError(
                    "MusicasSelecionadas",
                    "Uma ou mais músicas selecionadas são inválidas."
                );
            }


            // Verificar se todas as músicas pertencem
            // a pelo menos um dos gêneros selecionados

            if (idsGeneros.Count > 0)
            {
                var musicasInvalidas = musicas
                    .Where(m => !m.IdGeneroMusical.Any(
                        g => idsGeneros.Contains(g.IdGeneroMusical)
                    ))
                    .ToList();

                if (musicasInvalidas.Any())
                {
                    ModelState.AddModelError(
                        "MusicasSelecionadas",
                        "Todas as músicas devem pertencer aos gêneros selecionados."
                    );
                }
            }
        }


        // =====================================
        // RETORNAR FORMULÁRIO COM ERROS
        // =====================================

        if (!ModelState.IsValid)
        {
            model.GenerosSelecionados = idsGeneros;

            model.MusicasSelecionadas = idsMusicas;

            await CarregarDadosCadastro(model);

            return View(model);
        }


        // =====================================
        // CRIAR PASTA DE IMAGENS
        // =====================================

        var pasta = Path.Combine(
            _environment.WebRootPath,
            "imgs",
            "estacoes"
        );

        Directory.CreateDirectory(pasta);


        // Gerar nome único para a imagem

        var extensaoArquivo = Path.GetExtension(
            model.Foto!.FileName
        ).ToLowerInvariant();

        var nomeArquivo =
            Guid.NewGuid().ToString() + extensaoArquivo;

        var caminho = Path.Combine(pasta, nomeArquivo);


        // Salvar imagem

        using (var stream = new FileStream(
            caminho,
            FileMode.Create))
        {
            await model.Foto.CopyToAsync(stream);
        }


        // =====================================
        // CRIAR ESTAÇÃO
        // =====================================

        var estacao = new Estacao
        {
            NomeEstacao = model.NomeEstacao,

            ImagemEstacao = "/imgs/estacoes/" + nomeArquivo
        };


        // Associar gêneros à estação

        foreach (var genero in generos)
        {
            estacao.IdGeneroMusical.Add(genero);
        }


        // Associar músicas à estação

        foreach (var musica in musicas)
        {
            estacao.IdMusica.Add(musica);
        }


        // =====================================
        // SALVAR NO BANCO DE DADOS
        // =====================================

        _context.Estacao.Add(estacao);

        await _context.SaveChangesAsync();


        // Mensagem de sucesso

        TempData["Sucesso"] =
            "Estação cadastrada com sucesso!";


        // Redirecionar para a estação cadastrada

        return RedirectToAction(
            nameof(Index),
            new { id = estacao.IdEstacao }
        );
    }


    // =====================================
    // CARREGAR DADOS DO CADASTRO
    // =====================================

    private async Task CarregarDadosCadastro(
        CadastrarEstacaoViewModel model)
    {
        model.GenerosDisponiveis = await _context.GeneroMusical
            .AsNoTracking()
            .OrderBy(g => g.Nome)
            .ToListAsync();

        model.MusicasDisponiveis = await _context.Musica
            .AsNoTracking()
            .Include(m => m.IdGeneroMusical)
            .OrderBy(m => m.NomeMusica)
            .ToListAsync();
    }


    // =====================================
    // FAVORITAR E DESFAVORITAR ESTAÇÃO
    // =====================================

    [Authorize(Roles = "Ouvinte")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleFavorito(int idEstacao)
    {
        if (!int.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out var idUsuario))
        {
            return Unauthorized();
        }

        var ouvinte = await _context.Ouvinte
            .FirstOrDefaultAsync(o => o.IdUsuario == idUsuario);

        if (ouvinte == null)
            return NotFound();

        if (!await _context.Set<Estacao>()
            .AnyAsync(e => e.IdEstacao == idEstacao))
        {
            return NotFound();
        }

        var favorito = await _context.Set<FavoritoEstacao>()
            .FirstOrDefaultAsync(f =>
                f.IdEstacao == idEstacao &&
                f.IdOuvinte == ouvinte.IdOuvinte
            );

        if (favorito == null)
        {
            _context.Set<FavoritoEstacao>().Add(
                new FavoritoEstacao
                {
                    IdEstacao = idEstacao,

                    IdOuvinte = ouvinte.IdOuvinte
                }
            );
        }
        else
        {
            _context.Set<FavoritoEstacao>().Remove(favorito);
        }

        await _context.SaveChangesAsync();

        return Ok(new
        {
            favoritada = favorito == null
        });
    }
}