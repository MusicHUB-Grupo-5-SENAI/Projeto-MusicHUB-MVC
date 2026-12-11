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

        var artistas = await _context.Artista
            .Where(a => EF.Functions.Like(a.Nome, $"%{texto}%")) //* EF.Functions.Like() -> Funciona como o LIKE do SQL. % -> Diz que pode ter qualquer texto antes ou depois.
            .Take(5) //* Take() -> Funciona como o TOP do SQL, ele irá pegar apenas os 5 primeiros resultados.
            .Select(a => new {a.IdArtista, a.Nome}) //* Seleciona apenas o Id e Nome e retorna uma nova lista ao inves da coluna inteira.
            .ToListAsync();
        
        return Json(new {artistas});
    }
}