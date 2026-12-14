namespace Projeto_MusicHUB_MVC_1.ViewModels;

public class EstacaoViewModel
{
    public int? IdEstacao { get; set; }
    public bool EhFavorita { get; set; }
    public string Nome { get; set; } = "";
    public string Imagem { get; set; } = "";
    public int TotalMusicas { get; set; }
    public string DuracaoTotal { get; set; } = "";

    public List<MusicaLinhaViewModel> Musicas { get; set; } = new();
}

public class MusicaLinhaViewModel
{
    public int IdMusica { get; set; }
    public bool EhFavorita { get; set; }
    public List<ArtistaViewModel> ListaArtistas { get; set; } = new();

    public int Numero { get; set; }
    public string Nome { get; set; } = "";
    public string Artistas { get; set; } = "";
    public string Duracao { get; set; } = "";

    public string ArquivoMusica { get; set; } = "";
    public string ImagemMusica { get; set; } = "";
}