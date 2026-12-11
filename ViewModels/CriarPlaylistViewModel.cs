using System.ComponentModel.DataAnnotations;

namespace Projeto_MusicHUB_MVC_1.ViewModels
{
    public class CriarPlaylistViewModel
    {
        [Required(ErrorMessage = "Informe o nome da playlist.")]
        [StringLength(100)]
        public string NomePlaylist { get; set; } = string.Empty;

        [StringLength(200)]
        public string? DescricaoPlaylist { get; set; }

        public IFormFile? Imagem { get; set; }
    }
}