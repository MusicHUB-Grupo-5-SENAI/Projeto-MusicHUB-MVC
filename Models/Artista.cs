using System;
using System.Collections.Generic;

namespace Projeto_MusicHUB_MVC_1.Models;

public partial class Artista
{
    public int IdArtista { get; set; }

    public string Nome { get; set; } = null!;

    public string Nacionalidade { get; set; } = null!;

    public string? ImagemArtista { get; set; }

    public virtual ICollection<FavoritoArtista> FavoritoArtista { get; set; } = new List<FavoritoArtista>();

    public virtual ICollection<Album> IdAlbum { get; set; } = new List<Album>();

    public virtual ICollection<GeneroMusical> IdGeneroMusical { get; set; } = new List<GeneroMusical>();

    public virtual ICollection<Musica> IdMusica { get; set; } = new List<Musica>();
}
