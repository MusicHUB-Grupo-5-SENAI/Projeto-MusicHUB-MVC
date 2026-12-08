using System;
using System.Collections.Generic;

namespace Projeto_MusicHUB_MVC_1.Models;

public partial class Estacao
{
    public int IdEstacao { get; set; }

    public string NomeEstacao { get; set; } = null!;

    public string ImagemEstacao { get; set; } = null!;

    public virtual ICollection<FavoritoEstacao> FavoritoEstacao { get; set; } = new List<FavoritoEstacao>();

    public virtual ICollection<GeneroMusical> IdGeneroMusical { get; set; } = new List<GeneroMusical>();

    public virtual ICollection<Musica> IdMusica { get; set; } = new List<Musica>();
}
