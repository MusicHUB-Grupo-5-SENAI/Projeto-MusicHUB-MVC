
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
            .AsNoTracking()
            .Include(e => e.IdGeneroMusical)
            .AsQueryable();

        var estacao = id.HasValue
            ? await query.FirstOrDefaultAsync(
                e => e.IdEstacao == id.Value
            )
            : await query.FirstOrDefaultAsync();

        if (estacao == null)
            return NotFound();


        // Buscar os gêneros da estação

        var idsGenerosEstacao = estacao.IdGeneroMusical
            .Select(g => g.IdGeneroMusical)
            .ToList();


        // Buscar todas as músicas dos gêneros da estação

        var musicas = await _context.Musica
            .AsNoTracking()
            .Include(m => m.IdArtista)
            .Where(m => m.IdGeneroMusical.Any(
                g => idsGenerosEstacao.Contains(g.IdGeneroMusical)
            ))
            .OrderBy(m => m.IdMusica)
            .ToListAsync();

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
        // RETORNAR FORMULÁRIO COM ERROS
        // =====================================

        if (!ModelState.IsValid)
        {
            model.GenerosSelecionados = idsGeneros;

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
    // EDITAR ESTAÇÃO - GET
    // =====================================

    [Authorize(Roles = "Administrador")]
    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var estacao = await _context.Estacao
            .AsNoTracking()
            .Include(e => e.IdGeneroMusical)
            .FirstOrDefaultAsync(e => e.IdEstacao == id);

        if (estacao == null)
        {
            return NotFound();
        }


        // Preencher formulário com os dados atuais

        var model = new EditarEstacaoViewModel
        {
            IdEstacao = estacao.IdEstacao,

            NomeEstacao = estacao.NomeEstacao,

            ImagemAtual = estacao.ImagemEstacao,

            GenerosSelecionados = estacao.IdGeneroMusical
                .Select(g => g.IdGeneroMusical)
                .ToList()
        };

        await CarregarDadosEdicao(model);

        return View(model);
    }


    // =====================================
    // EDITAR ESTAÇÃO - POST
    // =====================================

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(
        int id,
        EditarEstacaoViewModel model)
    {
        if (id != model.IdEstacao)
        {
            return BadRequest();
        }


        // Buscar estação

        var estacao = await _context.Estacao
            .AsTracking()
            .Include(e => e.IdGeneroMusical)
            .FirstOrDefaultAsync(e => e.IdEstacao == id);

        if (estacao == null)
        {
            return NotFound();
        }

        model.ImagemAtual = estacao.ImagemEstacao;


        // =====================================
        // VALIDAR NOVA IMAGEM
        // =====================================

        if (model.Foto != null)
        {
            var extensao = Path.GetExtension(
                model.Foto.FileName
            ).ToLowerInvariant();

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
                .AsTracking()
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
        // RETORNAR FORMULÁRIO COM ERROS
        // =====================================

        if (!ModelState.IsValid)
        {
            model.GenerosSelecionados = idsGeneros;

            await CarregarDadosEdicao(model);

            return View(model);
        }


        // =====================================
        // ATUALIZAR NOME DA ESTAÇÃO
        // =====================================

        estacao.NomeEstacao = model.NomeEstacao;


        // =====================================
        // ATUALIZAR RELACIONAMENTO COM GÊNEROS
        // =====================================

        var generosRemovidos = estacao.IdGeneroMusical
            .Where(g =>
                !idsGeneros.Contains(g.IdGeneroMusical)
            )
            .ToList();

        foreach (var genero in generosRemovidos)
        {
            estacao.IdGeneroMusical.Remove(genero);
        }

        foreach (var genero in generos)
        {
            if (!estacao.IdGeneroMusical.Any(g =>
                g.IdGeneroMusical == genero.IdGeneroMusical))
            {
                estacao.IdGeneroMusical.Add(genero);
            }
        }


        // =====================================
        // ATUALIZAR CAPA DA ESTAÇÃO
        // =====================================

        string? caminhoNovaFoto = null;

        try
        {
            if (model.Foto != null)
            {
                var pasta = Path.Combine(
                    _environment.WebRootPath,
                    "imgs",
                    "estacoes"
                );

                Directory.CreateDirectory(pasta);

                var extensaoArquivo = Path.GetExtension(
                    model.Foto.FileName
                ).ToLowerInvariant();

                var nomeArquivo =
                    Guid.NewGuid().ToString() + extensaoArquivo;

                caminhoNovaFoto = Path.Combine(
                    pasta,
                    nomeArquivo
                );

                using (var stream = new FileStream(
                    caminhoNovaFoto,
                    FileMode.CreateNew))
                {
                    await model.Foto.CopyToAsync(stream);
                }

                estacao.ImagemEstacao =
                    "/imgs/estacoes/" + nomeArquivo;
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
                "Não foi possível salvar as alterações da estação."
            );

            await CarregarDadosEdicao(model);

            return View(model);
        }


        // Mensagem de sucesso

        TempData["Sucesso"] =
            "Estação atualizada com sucesso!";


        // Redirecionar para a estação

        return RedirectToAction(
            nameof(Index),
            new { id = estacao.IdEstacao }
        );
    }


    // =====================================
    // EXCLUIR ESTAÇÃO - POST
    // =====================================

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Excluir(int id)
    {
        var estacao = await _context.Estacao
            .AsTracking()
            .Include(e => e.IdGeneroMusical)
            .Include(e => e.IdMusica)
            .Include(e => e.FavoritoEstacao)
            .FirstOrDefaultAsync(e => e.IdEstacao == id);

        if (estacao == null)
        {
            return NotFound();
        }


        // Remover favoritos da estação

        _context.Set<FavoritoEstacao>().RemoveRange(
            estacao.FavoritoEstacao
        );


        // Remover vínculos com gêneros

        estacao.IdGeneroMusical.Clear();


        // Remover vínculos com músicas

        estacao.IdMusica.Clear();


        // Excluir apenas a estação

        _context.Estacao.Remove(estacao);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            TempData["Erro"] =
                "Não foi possível excluir a estação.";

            return RedirectToAction(
                nameof(Editar),
                new { id }
            );
        }


        // Mensagem de sucesso

        TempData["Sucesso"] =
            "Estação excluída com sucesso!";

        return RedirectToAction("Explore", "Home");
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
    }


    // =====================================
    // CARREGAR DADOS DA EDIÇÃO
    // =====================================

    private async Task CarregarDadosEdicao(
        EditarEstacaoViewModel model)
    {
        model.GenerosDisponiveis = await _context.GeneroMusical
            .AsNoTracking()
            .OrderBy(g => g.Nome)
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
