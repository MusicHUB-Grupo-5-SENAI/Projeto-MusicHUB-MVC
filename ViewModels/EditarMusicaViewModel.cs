
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Projeto_MusicHUB_MVC_1.Models;

namespace Projeto_MusicHUB_MVC_1.ViewModels;

public class EditarMusicaViewModel
{
    public int IdMusica { get; set; }

    [Required(ErrorMessage = "Informe o nome da música.")]
    [StringLength(100, ErrorMessage = "O nome da música deve possuir no máximo 100 caracteres.")]
    public string NomeMusica { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a data de lançamento.")]
    public DateOnly? DataLancamento { get; set; }

    [Range(0, 600, ErrorMessage = "Informe uma quantidade válida de minutos.")]
    public int DuracaoMinutos { get; set; }

    [Range(0, 59, ErrorMessage = "Os segundos devem estar entre 0 e 59.")]
    public int DuracaoSegundosParte { get; set; }

    public string? ImagemAtual { get; set; }

    public string? AudioAtual { get; set; }

    public int DuracaoAtualSegundos { get; set; }

    public IFormFile? Foto { get; set; }

    public IFormFile? ArquivoAudio { get; set; }

    public int? IdAlbumSelecionado { get; set; }

    [Required(ErrorMessage = "Selecione pelo menos um artista.")]
    [MinLength(1, ErrorMessage = "Selecione pelo menos um artista.")]
    public List<int> ArtistasSelecionados { get; set; } = new();

    [Required(ErrorMessage = "Selecione pelo menos um gênero musical.")]
    [MinLength(1, ErrorMessage = "Selecione pelo menos um gênero musical.")]
    public List<int> GenerosSelecionados { get; set; } = new();

    public List<Artista> ArtistasDisponiveis { get; set; } = new();

    public List<GeneroMusical> GenerosDisponiveis { get; set; } = new();

    public List<Album> AlbunsDisponiveis { get; set; } = new();
}
