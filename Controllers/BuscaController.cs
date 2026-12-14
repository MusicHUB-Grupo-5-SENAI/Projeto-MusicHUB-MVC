using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Projeto_MusicHUB_MVC_1.Data;

namespace Projeto_MusicHUB_MVC_1.Controllers;

[Authorize]
public class BuscaController : Controller
{
    private readonly AppDbContext _context;

    public BuscaController (AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Busca(string texto)
    {
        if (string.IsNullOrWhiteSpace(texto) || texto.Trim().Length < 2) //* Verifica se há algo escrito no campo de busca e se é menor que 2 caracteres.
        {
            return Json(new {}); //* Retorna um json vazio.
        }

        texto = texto.Trim(); //* Retira os espaços vazios de ambas as pontas.

        var termoPadrao = $"%{texto}%";

        var artistas = await _context.Artista //! Pesquisa de artista
            .Where(a => EF.Functions.Like(EF.Functions.Collate(a.Nome, "Latin1_General_100_CI_AI"), termoPadrao)) //* EF.Functions.Like() -> Funciona como o LIKE do SQL. % -> Diz que pode ter qualquer texto antes ou depois.
            .OrderByDescending(a => a.Nome.StartsWith(texto)) //* Ordena o resultado pelo nome priorizando resultados que iniciam com oque é digitado e depois os que apenas contem.
            .Take(5) //* Take() -> Funciona como o TOP do SQL, ele irá pegar apenas os 5 primeiros resultados.
            .Select(a => new {a.IdArtista, a.Nome, imagem = a.ImagemArtista}) //* Seleciona apenas o Id e Nome e retorna uma nova lista ao inves da coluna inteira.
            .ToListAsync();
        

        var musicas = await _context.Musica //! Pesquisa de musica
            .Where(m => EF.Functions.Like(EF.Functions.Collate(m.NomeMusica, "Latin1_General_100_CI_AI"), termoPadrao) || m.IdArtista.Any(a => EF.Functions.Like(EF.Functions.Collate(a.Nome, "Latin1_General_100_CI_AI"), termoPadrao)))
            .OrderByDescending(m => m.NomeMusica.StartsWith(texto))
            .Take(5)
            .Select(m => new {m.IdMusica, m.NomeMusica, imagem = m.ImagemMusica, artistas = m.IdArtista.Select(a => a.Nome).ToList(), m.DuracaoSegundos})
            .ToListAsync();
        
        var albuns = await _context.Album //! Pesquisa de album
            .Where(a => EF.Functions.Like(EF.Functions.Collate(a.TituloAlbum, "Latin1_General_100_CI_AI"), termoPadrao) || a.IdArtista.Any(ar => EF.Functions.Like(EF.Functions.Collate(ar.Nome, "Latin1_General_100_CI_AI"), termoPadrao)))
            .OrderByDescending(a => a.TituloAlbum.StartsWith(texto))
            .Take(5)
            .Select(a => new {a.IdAlbum, a.TituloAlbum, imagem = a.ImagemAlbum, artistas = a.IdArtista.Select(ar => ar.Nome).ToList()})
            .ToListAsync();
        
        var estacoes = await _context.Estacao //! Pesquisa de estação
            .Where(e => EF.Functions.Like(EF.Functions.Collate(e.NomeEstacao, "Latin1_General_100_CI_AI"), termoPadrao))
            .OrderByDescending(e => e.NomeEstacao.StartsWith(texto))
            .Take(5)
            .Select(e => new {e.IdEstacao, e.NomeEstacao, imagem = e.ImagemEstacao})
            .ToListAsync();

        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var idUsuario);
        var playlists = await _context.Playlist //! Pesquisa de playlist
            .Where(p => p.IdOuvinteNavigation.IdUsuario == idUsuario && EF.Functions.Like(EF.Functions.Collate(p.NomePlaylist, "Latin1_General_100_CI_AI"), termoPadrao))
            .OrderByDescending(p => p.NomePlaylist.StartsWith(texto))
            .Take(5)
            .Select(p => new {p.IdPlaylist, p.NomePlaylist, imagem = p.ImagemPlaylist})
            .ToListAsync();

        
        return Json(new {artistas, musicas, albuns, estacoes, playlists});
    }
}