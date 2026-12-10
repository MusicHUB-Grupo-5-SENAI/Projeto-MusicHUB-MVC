namespace Projeto_MusicHUB_MVC_1.ViewModels
{
    public class HomeExploreViewModel
    {
        public List<MusicaCardViewModel> MusicasEmAlta { get; set; } = new();
        public List<GeneroCardViewModel> EstilosEmAlta { get; set; } = new();
        public List<AlbumCardViewModel> Albuns { get; set; } = new();
    }

    public class GeneroCardViewModel
    {
        public int IdGeneroMusical { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string ImagemGenero { get; set; } = string.Empty;
    }
}