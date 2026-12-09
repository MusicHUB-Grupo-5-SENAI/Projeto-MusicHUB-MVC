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

            if (genero == null)
                return NotFound();

            var musicasGenero = await _context.Musica
                .AsNoTracking()
                .Include(m => m.IdArtista)
                .Where(m => m.IdGeneroMusical.Any(g => g.IdGeneroMusical == generoId.Value))
                .OrderBy(m => m.IdMusica)
                .ToListAsync();

            var totalSegundosGenero = musicasGenero.Sum(m => m.DuracaoSegundos);

            var vmGenero = new EstacaoViewModel
            {
                Nome = $"Estação {genero.Nome}",
                Imagem = $"{genero.Nome}.png",
                TotalMusicas = musicasGenero.Count,
                DuracaoTotal = DuracaoHelper.Total(totalSegundosGenero),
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

        // 2. Caso venha da Home clicando em uma Estação (id) ou direto no menu
        var query = _context.Set<Estacao>()
            .AsNoTracking()
            .Include(e => e.IdMusica)
                .ThenInclude(m => m.IdArtista)
            .AsQueryable();

        var estacao = id.HasValue
            ? await query.FirstOrDefaultAsync(e => e.IdEstacao == id.Value)
            : await query.FirstOrDefaultAsync();

        if (estacao == null)
            return NotFound();

        var musicas = estacao.IdMusica.OrderBy(m => m.IdMusica).ToList();
        var totalSegundos = musicas.Sum(m => m.DuracaoSegundos);

        // Remove "imgs/" caso venha salvo no banco, pois a View já usa src="~/imgs/@Model.Imagem"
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