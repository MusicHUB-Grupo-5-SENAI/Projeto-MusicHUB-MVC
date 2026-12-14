namespace Projeto_MusicHUB_MVC_1.ViewModels
{
    public class AlbumViewModel
    {
        public int IdAlbum { get; set; }
        public string TituloAlbum { get; set; } = string.Empty;
        public string ImagemAlbum { get; set; } = string.Empty;
        public string NomesArtistas { get; set; } = string.Empty;
        public string AnoLancamento { get; set; } = string.Empty;
        public int TotalMusicas { get; set; }
        public string DuracaoTotal { get; set; } = string.Empty;

        public bool EhFavorito { get; set; }

        public List<ArtistaViewModel> Artistas { get; set; } = new();
        public List<AlbumMusicaItemViewModel> Faixas { get; set; } = new();
        public List<MusicaCardViewModel> RelacionadosArtista { get; set; } = new();
    }

    public class AlbumMusicaItemViewModel
    {
        public int IdMusica { get; set; }
        public int Numero { get; set; }
        public string NomeMusica { get; set; } = string.Empty;
        public string NomesArtistas { get; set; } = string.Empty;
        public string Duracao { get; set; } = string.Empty;
        public string ArquivoMusica { get; set; } = string.Empty;

        public bool EhFavorita { get; set; }

        public List<ArtistaViewModel> Artistas { get; set; } = new();
    }
}