using System.ComponentModel.DataAnnotations;
using Projeto_MusicHUB_MVC_1.Models;

namespace Projeto_MusicHUB_MVC_1.ViewModels;

public class EditarArtistaViewModel
{
    public int IdArtista { get; set; }

    [Required(ErrorMessage = "Informe o nome do artista.")]
    [StringLength(50, ErrorMessage = "O nome do artista deve possuir no máximo 50 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a nacionalidade do artista.")]
    [StringLength(50, ErrorMessage = "A nacionalidade deve possuir no máximo 50 caracteres.")]
    public string Nacionalidade { get; set; } = string.Empty;

    public string? ImagemAtual { get; set; }

    public IFormFile? Foto { get; set; }

    [Required(ErrorMessage = "Selecione um gênero musical.")]
    public int? GeneroSelecionado { get; set; }

    public List<GeneroMusical> GenerosDisponiveis { get; set; } = new();
}