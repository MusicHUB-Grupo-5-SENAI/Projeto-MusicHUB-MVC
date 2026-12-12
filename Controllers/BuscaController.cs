using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Projeto_MusicHUB_MVC_1.Data;

namespace Projeto_MusicHUB_MVC_1.Controllers;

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
            .Where(a => EF.Functions.Like(a.Nome, termoPadrao)) //* EF.Functions.Like() -> Funciona como o LIKE do SQL. % -> Diz que pode ter qualquer texto antes ou depois.
            .OrderByDescending(a => a.Nome.StartsWith(texto)) //* Ordena o resultado pelo nome priorizando resultados que iniciam com oque é digitado e depois os que apenas contem.
            .Take(5) //* Take() -> Funciona como o TOP do SQL, ele irá pegar apenas os 5 primeiros resultados.
            .Select(a => new {a.IdArtista, a.Nome}) //* Seleciona apenas o Id e Nome e retorna uma nova lista ao inves da coluna inteira.
            .ToListAsync();
        

        var musicas = await _context.Musica //! Pesquisa de musica
            .Where(m => EF.Functions.Like(m.NomeMusica, termoPadrao))
            .OrderByDescending(m => m.NomeMusica.StartsWith(texto))
            .Take(5)
            .Select(m => new {m.IdMusica, m.NomeMusica})
            .ToListAsync();
        
        var albuns = await _context.Album //! Pesquisa de album
            .Where(a => EF.Functions.Like(a.TituloAlbum, termoPadrao))
            .OrderByDescending(a => a.TituloAlbum.StartsWith(texto))
            .Take(5)
            .Select(a => new {a.IdAlbum, a.TituloAlbum})
            .ToListAsync();
        
        var estacoes = await _context.Estacao //! Pesquisa de estação
            .Where(e => EF.Functions.Like(e.NomeEstacao, termoPadrao))
            .OrderByDescending(e => e.NomeEstacao.StartsWith(texto))
            .Take(5)
            .Select(e => new {e.IdEstacao, e.NomeEstacao})
            .ToListAsync();

        var playlists = await _context.Playlist //! Pesquisa de playlist
            .Where(p => EF.Functions.Like(p.NomePlaylist, termoPadrao))
            .OrderByDescending(p => p.NomePlaylist.StartsWith(texto))
            .Take(5)
            .Select(p => new {p.IdPlaylist, p.NomePlaylist})
            .ToListAsync();

        
        return Json(new {artistas, musicas, albuns, estacoes, playlists});
    }
}