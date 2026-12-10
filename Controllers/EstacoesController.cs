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

    public async Task<IActionResult> Index(int? id, int? generoId)
    {
        var ouvinte = User.IsInRole("Ouvinte") &&
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var idUsuario)
            ? await _context.Ouvinte.FirstOrDefaultAsync(o => o.IdUsuario == idUsuario)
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
                .FirstOrDefaultAsync(g => g.IdGeneroMusical == generoId.Value);

            if (genero != null)
            {
                Nome = $"Estação {genero.Nome}",
                Imagem = $"{genero.Nome}.png",
                TotalMusicas = musicasGenero.Count,
                DuracaoTotal = DuracaoHelper.Total(totalSegundosGenero),

                Musicas = musicasGenero
                    .Select((m, i) => new MusicaLinhaViewModel
                    {
                        IdMusica = m.IdMusica,
                        EhFavorita = musicasFavoritas.Contains(m.IdMusica),

                        ListaArtistas = m.IdArtista.Select(a => new ArtistaViewModel
                        {
                            IdArtista = a.IdArtista,
                            Nome = a.Nome
                        }).ToList(),

                        Numero = i + 1,
                        Nome = m.NomeMusica,

                        Artistas = m.IdArtista.Any()
                            ? string.Join(", ", m.IdArtista.Select(a => a.Nome))
                            : "Artista desconhecido",

                        Duracao = DuracaoHelper.Musica(m.DuracaoSegundos)
                    })
                    .ToList()
            };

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

        // Estação cadastrada no banco
        var query = _context.Set<Estacao>()
            .AsTracking()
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

        var musicas = estacao.IdMusica
            .OrderBy(m => m.IdMusica)
            .ToList();

        var totalSegundos = musicas.Sum(m => m.DuracaoSegundos);

        var imagemLimpa = string.IsNullOrEmpty(estacao.ImagemEstacao)
            ? "estacao-padrao.png"
            : estacao.ImagemEstacao.Replace("imgs/", "").TrimStart('/');

        var vm = new EstacaoViewModel
        {
            IdEstacao = estacao.IdEstacao,

            EhFavorita = ouvinte != null && await _context.Set<FavoritoEstacao>()
                .AnyAsync(f => f.IdEstacao == estacao.IdEstacao &&
                               f.IdOuvinte == ouvinte.IdOuvinte),

            Nome = estacao.NomeEstacao,
            Imagem = imagemLimpa,
            TotalMusicas = musicas.Count,
            DuracaoTotal = DuracaoHelper.Total(totalSegundos),

            Musicas = musicas
                .Select((m, i) => new MusicaLinhaViewModel
                {
                    IdMusica = m.IdMusica,
                    EhFavorita = musicasFavoritas.Contains(m.IdMusica),

                    ListaArtistas = m.IdArtista.Select(a => new ArtistaViewModel
                    {
                        IdArtista = a.IdArtista,
                        Nome = a.Nome
                    }).ToList(),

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

    [Authorize(Roles = "Ouvinte")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleFavorito(int idEstacao)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var idUsuario))
            return Unauthorized();

        var ouvinte = await _context.Ouvinte
            .FirstOrDefaultAsync(o => o.IdUsuario == idUsuario);

        if (ouvinte == null)
            return NotFound();

        if (!await _context.Set<Estacao>().AnyAsync(e => e.IdEstacao == idEstacao))
            return NotFound();

        var favorito = await _context.Set<FavoritoEstacao>()
            .FirstOrDefaultAsync(f => f.IdEstacao == idEstacao &&
                                      f.IdOuvinte == ouvinte.IdOuvinte);

        if (favorito == null)
        {
            _context.Set<FavoritoEstacao>().Add(new FavoritoEstacao
            {
                IdEstacao = idEstacao,
                IdOuvinte = ouvinte.IdOuvinte
            });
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
