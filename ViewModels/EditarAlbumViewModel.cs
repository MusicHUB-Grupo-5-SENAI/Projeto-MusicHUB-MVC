
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Projeto_MusicHUB_MVC_1.Models;

namespace Projeto_MusicHUB_MVC_1.ViewModels;

public class EditarAlbumViewModel
{
    public int IdAlbum { get; set; }

    [Required(ErrorMessage = "Informe o título do álbum.")]
    [StringLength(150, ErrorMessage = "O título deve possuir no máximo 150 caracteres.")]
    public string TituloAlbum { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a data de lançamento.")]
    public DateOnly? DataLancamento { get; set; }

    public string? ImagemAtual { get; set; }

    public IFormFile? Foto { get; set; }

    [Required(ErrorMessage = "Selecione pelo menos um artista.")]
    [MinLength(1, ErrorMessage = "Selecione pelo menos um artista.")]
    public List<int> ArtistasSelecionados { get; set; } = new();

    [Required(ErrorMessage = "Selecione pelo menos uma música.")]
    [MinLength(1, ErrorMessage = "Selecione pelo menos uma música.")]
    public List<int> MusicasSelecionadas { get; set; } = new();

    public List<Musica> MusicasDisponiveis { get; set; } = new();

    public List<Artista> ArtistasDisponiveis { get; set; } = new();
}
