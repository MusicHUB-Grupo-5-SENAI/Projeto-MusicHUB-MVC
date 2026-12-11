namespace Projeto_MusicHUB_MVC_1.ViewModels
{
    public class PlaylistViewModel
    {
        public int IdPlaylist { get; set; }

        public string NomePlaylist { get; set; } = string.Empty;

        public string? DescricaoPlaylist { get; set; }

        public string ImagemPlaylist { get; set; } = string.Empty;

        public string NomeOuvinte { get; set; } = string.Empty;

        public int TotalMusicas { get; set; }

        public string DuracaoTotal { get; set; } = string.Empty;

        public List<PlaylistMusicaViewModel> Musicas { get; set; } = new();

        public List<PlaylistMusicaViewModel> Recomendacoes { get; set; } = new();
    }

    public class PlaylistMusicaViewModel
    {
        public int IdMusica { get; set; }

        public int Numero { get; set; }

        public string NomeMusica { get; set; } = string.Empty;

        public string ImagemMusica { get; set; } = string.Empty;

        public string ArquivoMusica { get; set; } = string.Empty;

        public string Duracao { get; set; } = string.Empty;

        public string NomesArtistas { get; set; } = string.Empty;

        public bool EhFavorita { get; set; }

        public List<ArtistaViewModel> Artistas { get; set; } = new();
    }
}