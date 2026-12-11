namespace Projeto_MusicHUB_MVC_1.ViewModels;

public class MusicaViewModel
{
    public int IdMusica { get; set; }
    public string NomeMusica { get; set; } = string.Empty;
    public string ImagemMusica { get; set; } = string.Empty;
    public string ArquivoMusica { get; set; } = string.Empty;
    public int AnoLancamento { get; set; }
    public string DataLancamentoFormatada { get; set; } = string.Empty;
    public string DuracaoFormatada { get; set; } = string.Empty;

    public int? IdAlbum { get; set; }
    public string? TituloAlbum { get; set; }

    public bool EhFavorita { get; set; }

    public List<ArtistaViewModel> Artistas { get; set; } = new();
    public List<string> Generos { get; set; } = new();

    public List<MusicaCardViewModel> Recomendacoes { get; set; } = new();
    public List<MusicaCardViewModel> OutrasDoArtista { get; set; } = new();
}

public class ArtistaResumoViewModel
{
    public int IdArtista { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Foto { get; set; }
}