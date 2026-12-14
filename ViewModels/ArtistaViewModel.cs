namespace Projeto_MusicHUB_MVC_1.ViewModels
{
    public class ArtistaViewModel
    {
        public int IdArtista { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string ImagemArtista { get; set; } = string.Empty;
        public string GeneroPrincipal { get; set; } = string.Empty;
        public int TotalInscritos { get; set; }
        public bool UsuarioInscrito { get; set; }

        public List<AlbumCardViewModel> AlbunsPrincipais { get; set; } = new();
        public List<ArtistaMusicaItemViewModel> MusicasPrincipais { get; set; } = new();
    }

    public class ArtistaMusicaItemViewModel
    {
        public int IdMusica { get; set; }
        public int Numero { get; set; }
        public string NomeMusica { get; set; } = string.Empty;
        public string ImagemMusica { get; set; } = string.Empty;
        public string NomesArtistas { get; set; } = string.Empty;
        public string Duracao { get; set; } = string.Empty;
        public string ArquivoMusica { get; set; } = string.Empty;
        public bool EhFavorita { get; set; }
        public List<ArtistaViewModel> Artistas { get; set; } = new();
    }
}