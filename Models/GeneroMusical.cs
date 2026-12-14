using System;
using System.Collections.Generic;

namespace Projeto_MusicHUB_MVC_1.Models;

public partial class GeneroMusical
{
    public int IdGeneroMusical { get; set; }

    public string Nome { get; set; } = null!;

    public virtual ICollection<Artista> IdArtista { get; set; } = new List<Artista>();

    public virtual ICollection<Estacao> IdEstacao { get; set; } = new List<Estacao>();

    public virtual ICollection<Musica> IdMusica { get; set; } = new List<Musica>();
}
