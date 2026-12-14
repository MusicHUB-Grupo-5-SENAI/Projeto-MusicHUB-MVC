namespace Projeto_MusicHUB_MVC_1.ViewModels
{
    public class HomeIndexViewModel
    {
        public List<MusicaCardViewModel> MusicasRecomendadas { get; set; } = new();
        public List<MusicaCardViewModel> NovidadesSemana { get; set; } = new();
        public List<ArtistaCardViewModel> Artistas { get; set; } = new();
        public List<EstacaoCardViewModel> Estacoes { get; set; } = new();
    }

    public class MusicaCardViewModel
    {
        public int IdMusica { get; set; }
        public string NomeMusica { get; set; } = string.Empty;
        public string ImagemMusica { get; set; } = string.Empty;
        public string ArquivoMusica { get; set; } = string.Empty;
        public string NomesArtistas { get; set; } = string.Empty;
        public List<ArtistaViewModel> Artistas { get; set; } = new();
    }

    public class ArtistaCardViewModel
    {
        public int IdArtista { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string ImagemArtista { get; set; } = string.Empty;
    }

    public class EstacaoCardViewModel
    {
        public int IdEstacao { get; set; }
        public string NomeEstacao { get; set; } = string.Empty;
        public string ImagemEstacao { get; set; } = string.Empty;
    }
}