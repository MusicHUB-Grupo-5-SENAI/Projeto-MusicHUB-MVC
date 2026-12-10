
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

    public async Task<IActionResult> Index(int? id, int? generoId)
    {
        // 1. Caso venha da tela Explore clicando em um Estilo Musical (generoId)
        if (generoId.HasValue)
        {
            var genero = await _context.GeneroMusical
                .AsNoTracking()
                .FirstOrDefaultAsync(g => g.IdGeneroMusical == generoId.Value);

            if (genero != null)
            {
                var musicasGenero = await _context.Musica
                    .AsNoTracking()
                    .Include(m => m.IdArtista)
                    .Where(m => m.IdGeneroMusical.Any(g => g.IdGeneroMusical == generoId.Value))
                    .OrderBy(m => m.IdMusica)
                    .ToListAsync();

                var vmGenero = new EstacaoViewModel
                {
                    Nome = $"Estação {genero.Nome}",
                    Imagem = $"{genero.Nome}.png",
                    TotalMusicas = musicasGenero.Count,
                    DuracaoTotal = DuracaoHelper.Total(musicasGenero.Sum(m => m.DuracaoSegundos)),
                    Musicas = musicasGenero
                        .Select((m, i) => new MusicaLinhaViewModel
                        {
                            Numero = i + 1,
                            Nome = m.NomeMusica,
                            Artistas = m.IdArtista.Any()
                                ? string.Join(", ", m.IdArtista.Select(a => a.Nome))
                                : "Artista desconhecido",
                            Duracao = DuracaoHelper.Musica(m.DuracaoSegundos)
                        })
                        .ToList()
                };

                return View(vmGenero);
            }
        }

        // 2. Caso venha da Home clicando em uma Estação (id) ou direto no menu
        var query = _context.Set<Estacao>()
            .AsNoTracking()
            .Include(e => e.IdMusica)
                .ThenInclude(m => m.IdArtista)
            .AsQueryable();

        var estacao = id.HasValue
            ? await query.FirstOrDefaultAsync(e => e.IdEstacao == id.Value)
            : await query.FirstOrDefaultAsync();

        // Enquanto o banco ainda não tiver estações cadastradas, exibe a estação padrão completa
        if (estacao == null)
        {
            var vmPadrao = new EstacaoViewModel
            {
                Nome = "Sertanejo e Pagode",
                Imagem = "sertanejo_e_pagode-grupo_estacoes.png",
                TotalMusicas = 21,
                DuracaoTotal = "31 min 34 s",
                Musicas = new List<MusicaLinhaViewModel>
                {
                    new() { Numero = 1, Nome = "Seu Polícia (Ao Vivo)", Artistas = "Zé Neto & Cristiano", Duracao = "2:58" },
                    new() { Numero = 2, Nome = "SEM SENTIMENTO (Ao Vivo)", Artistas = "Luan Santana", Duracao = "2:22" },
                    new() { Numero = 3, Nome = "O Nosso Santo Bateu - Na Praia (Ao Vivo)", Artistas = "Matheus & Kauan", Duracao = "3:07" },
                    new() { Numero = 4, Nome = "Esqueça-me Se For Capaz", Artistas = "Marília Mendonça, Maiara & Maraisa", Duracao = "2:49" },
                    new() { Numero = 5, Nome = "Largado Às Traças (Ao Vivo)", Artistas = "Zé Neto & Cristiano", Duracao = "3:54" },
                    new() { Numero = 6, Nome = "Deixa Acontecer", Artistas = "Grupo Revelação", Duracao = "4:13" },
                    new() { Numero = 7, Nome = "Pé Na Areia (Ao Vivo)", Artistas = "Diogo Nogueira", Duracao = "3:42" },
                    new() { Numero = 8, Nome = "Tá Vendo Aquela Lua", Artistas = "Exaltasamba", Duracao = "3:16" },
                    new() { Numero = 9, Nome = "Até Que Durou (Ao Vivo)", Artistas = "Péricles", Duracao = "5:13" }
                }
            };

            return View(vmPadrao);
        }

        var musicas = estacao.IdMusica.OrderBy(m => m.IdMusica).ToList();
        var totalSegundos = musicas.Sum(m => m.DuracaoSegundos);

        var imagemLimpa = string.IsNullOrEmpty(estacao.ImagemEstacao)
            ? "estacao-padrao.png"
            : estacao.ImagemEstacao.Replace("imgs/", "").TrimStart('/');

        var vm = new EstacaoViewModel
        {
            Nome = estacao.NomeEstacao,
            Imagem = imagemLimpa,
            TotalMusicas = musicas.Count,
            DuracaoTotal = DuracaoHelper.Total(totalSegundos),
            Musicas = musicas
                .Select((m, i) => new MusicaLinhaViewModel
                {
                    Numero = i + 1,
                    Nome = m.NomeMusica,
                    Artistas = m.IdArtista.Any()
                        ? string.Join(", ", m.IdArtista.Select(a => a.Nome))
                        : "Artista desconhecido",
                    Duracao = DuracaoHelper.Musica(m.DuracaoSegundos)
                })
                .ToList()
        };

        return View(vm);
    }

    // GET: /Estacoes/Cadastrar
    [Authorize(Roles = "Administrador")]
    [HttpGet]
    public async Task<IActionResult> Cadastrar()
    {
        var model = new CadastrarEstacaoViewModel();

        await CarregarDadosCadastro(model);

        return View(model);
    }

    // POST: /Estacoes/Cadastrar
    [Authorize(Roles = "Administrador")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cadastrar(CadastrarEstacaoViewModel model)
    {
        // Validar imagem.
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

        // Validar músicas selecionadas.
        if (model.MusicasSelecionadas == null ||
            !model.MusicasSelecionadas.Any())
        {
            ModelState.AddModelError(
                "MusicasSelecionadas",
                "Selecione pelo menos uma música."
            );
        }
        else
        {
            var idsMusicas = model.MusicasSelecionadas
                .Distinct()
                .ToList();

            var quantidadeMusicas = await _context.Musica
                .CountAsync(m => idsMusicas.Contains(m.IdMusica));

            if (quantidadeMusicas != idsMusicas.Count)
            {
                ModelState.AddModelError(
                    "MusicasSelecionadas",
                    "Uma ou mais músicas selecionadas são inválidas."
                );
            }
        }

        // Retornar ao formulário caso existam erros.
        if (!ModelState.IsValid)
        {
            await CarregarDadosCadastro(model);

            return View(model);
        }

        // Criar pasta de imagens.
        var pasta = Path.Combine(
            _environment.WebRootPath,
            "imgs",
            "estacoes"
        );

        Directory.CreateDirectory(pasta);

        // Salvar imagem.
        var extensaoArquivo = Path.GetExtension(model.Foto!.FileName)
            .ToLowerInvariant();

        var nomeArquivo = Guid.NewGuid().ToString() + extensaoArquivo;

        var caminho = Path.Combine(pasta, nomeArquivo);

        using (var stream = new FileStream(caminho, FileMode.Create))
        {
            await model.Foto.CopyToAsync(stream);
        }

        // Buscar gêneros selecionados.
        var generos = await _context.GeneroMusical
            .Where(g => model.GenerosSelecionados.Contains(g.IdGeneroMusical))
            .ToListAsync();

        // Buscar músicas selecionadas.
        var musicas = await _context.Musica
            .Where(m => model.MusicasSelecionadas.Contains(m.IdMusica))
            .ToListAsync();

        // Criar estação.
        var estacao = new Estacao
        {
            NomeEstacao = model.NomeEstacao,
            ImagemEstacao = "/imgs/estacoes/" + nomeArquivo
        };

        // Associar gêneros.
        foreach (var genero in generos)
        {
            estacao.IdGeneroMusical.Add(genero);
        }

        // Associar músicas.
        foreach (var musica in musicas)
        {
            estacao.IdMusica.Add(musica);
        }

        _context.Estacao.Add(estacao);

        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Estação cadastrada com sucesso!";

        return RedirectToAction(nameof(Index), new { id = estacao.IdEstacao });
    }

    // Carregar gêneros e músicas disponíveis.
    private async Task CarregarDadosCadastro(CadastrarEstacaoViewModel model)
    {
        model.GenerosDisponiveis = await _context.GeneroMusical
            .AsNoTracking()
            .OrderBy(g => g.Nome)
            .ToListAsync();

        model.MusicasDisponiveis = await _context.Musica
            .AsNoTracking()
            .OrderBy(m => m.NomeMusica)
            .ToListAsync();
    }
}
