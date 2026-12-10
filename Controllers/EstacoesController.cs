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

    public EstacoesController(AppDbContext context)
    {
        _context = context;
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
}