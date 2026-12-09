using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Projeto_MusicHUB_MVC_1.ViewModels;

namespace Projeto_MusicHUB_MVC_1.Controllers;

[Authorize]
public class EstacoesController : Controller
{
    public IActionResult Index()
    {
        var estacao = new EstacoesViewModel
        {
            Nome = "Sertanejo e Pagode",
            Capa = "sertanejo_e_pagode-grupo_estacoes.png",
            Resumo = "21 músicas, 31 min 34 s",
            Musicas = new List<MusicaEstacaoViewModel>
            {
                new() { Numero = 1, Titulo = "Seu Polícia (Ao Vivo)", Artistas = "Zé Neto & Cristiano", Duracao = "2:58" },
                new() { Numero = 2, Titulo = "SEM SENTIMENTO (Ao Vivo)", Artistas = "Luan Santana", Duracao = "2:22" },
                new() { Numero = 3, Titulo = "O Nosso Santo Bateu - Na Praia (Ao Vivo)", Artistas = "Matheus & Kauan", Duracao = "3:07" },
                new() { Numero = 4, Titulo = "Esqueça-me Se For Capaz", Artistas = "Marília Mendonça, Maiara & Maraisa", Duracao = "2:49" },
                new() { Numero = 5, Titulo = "Largado Às Traças (Ao Vivo)", Artistas = "Zé Neto & Cristiano", Duracao = "3:54" },
                new() { Numero = 6, Titulo = "Deixa Acontecer", Artistas = "Grupo Revelação", Duracao = "4:13" },
                new() { Numero = 7, Titulo = "Pé Na Areia (Ao Vivo)", Artistas = "Diogo Nogueira", Duracao = "3:42" },
                new() { Numero = 8, Titulo = "Tá Vendo Aquela Lua", Artistas = "Exaltasamba", Duracao = "3:16" },
                new() { Numero = 9, Titulo = "Até Que Durou (Ao Vivo)", Artistas = "Péricles", Duracao = "5:13" }
            }
        };

        return View(estacao);
    }
}

