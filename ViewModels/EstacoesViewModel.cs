namespace Projeto_MusicHUB_MVC_1.ViewModels;

public class MusicaEstacaoViewModel
{
    public int Numero { get; set; } 
    public string Titulo { get; set; } = "";
    public string Artistas { get; set; } = "";
    public string Duracao { get; set; } = "";
}

public class EstacoesViewModel
{
    public string Nome { get; set; } = "";
    public string Capa { get; set; } = "";
    public string Resumo { get; set; } = "";
    public List<MusicaEstacaoViewModel> Musicas { get; set; } = new();
}

