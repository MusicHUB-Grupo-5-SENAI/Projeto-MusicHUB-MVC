namespace Projeto_MusicHUB_MVC_1.ViewModels;

public class EstacaoViewModel
{
    public string Nome { get; set; } = "";
    public string Imagem { get; set; } = "";
    public int TotalMusicas { get; set; }
    public string DuracaoTotal { get; set; } = "";
    public List<MusicaLinhaViewModel> Musicas { get; set; } = new();
}

public class MusicaLinhaViewModel
{
    public int Numero { get; set; }
    public string Nome { get; set; } = "";
    public string Artistas { get; set; } = "";
    public string Duracao { get; set; } = "";
}