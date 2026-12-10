namespace Projeto_MusicHUB_MVC_1.ViewModels;

public class ResumoMensalViewModel
{
    public string Mes { get; set; } = "";
    public bool EmAnalise { get; set; }
    public int MinutosOuvidos { get; set; }

    public int? IdArtista { get; set; }
    public string ArtistaMaisOuvido { get; set; } = "";
    public string ArtistaImagem { get; set; } = "";

    public int? IdMusica { get; set; }
    public string MusicaMaisOuvidaTitulo { get; set; } = "";
    public string MusicaMaisOuvidaCapa { get; set; } = "";
}

public class CapsulaViewModel
{
    public ResumoMensalViewModel MesAtual { get; set; } = new();
    public ResumoMensalViewModel MesAnterior { get; set; } = new();
}