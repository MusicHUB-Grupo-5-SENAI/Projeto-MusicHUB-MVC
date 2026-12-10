namespace Projeto_MusicHUB_MVC_1.ViewModels
{
    public class HomeFavoritoViewModel
    {
        public List<PlaylistCardViewModel> Playlists { get; set; } = new();
        public List<ArtistaCardViewModel> ArtistasFavoritos { get; set; } = new();
        public List<MusicaCardViewModel> MusicasFavoritas { get; set; } = new();
        public List<AlbumCardViewModel> AlbunsFavoritos { get; set; } = new();
        public List<EstacaoCardViewModel> EstacoesFavoritas { get; set; } = new();
    }

    public class PlaylistCardViewModel
    {
        public int IdPlaylist { get; set; }
        public string NomePlaylist { get; set; } = string.Empty;
        public string ImagemPlaylist { get; set; } = string.Empty;
    }

    public class AlbumCardViewModel
    {
        public int IdAlbum { get; set; }
        public string TituloAlbum { get; set; } = string.Empty;
        public string ImagemAlbum { get; set; } = string.Empty;
        public string NomesArtistas { get; set; } = string.Empty;
        public List<ArtistaViewModel> Artistas { get; set; } = new();
    }
}