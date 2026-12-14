
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Projeto_MusicHUB_MVC_1.Models;

namespace Projeto_MusicHUB_MVC_1.ViewModels;

public class EditarEstacaoViewModel
{
    public int IdEstacao { get; set; }

    [Required(ErrorMessage = "Informe o nome da estação.")]
    [StringLength(100, ErrorMessage = "O nome da estação deve possuir no máximo 100 caracteres.")]
    public string NomeEstacao { get; set; } = string.Empty;

    public string? ImagemAtual { get; set; }

    public IFormFile? Foto { get; set; }

    [Required(ErrorMessage = "Selecione pelo menos um gênero musical.")]
    [MinLength(1, ErrorMessage = "Selecione pelo menos um gênero musical.")]
    [MaxLength(2, ErrorMessage = "Selecione no máximo dois gêneros musicais.")]
    public List<int> GenerosSelecionados { get; set; } = new();

    public List<GeneroMusical> GenerosDisponiveis { get; set; } = new();
}
