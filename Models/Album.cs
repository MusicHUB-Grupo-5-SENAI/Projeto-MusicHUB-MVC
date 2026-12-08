using System;
using System.Collections.Generic;

namespace Projeto_MusicHUB_MVC_1.Models;

public partial class Album
{
    public int IdAlbum { get; set; }

    public string ImagemAlbum { get; set; } = null!;

    public string TituloAlbum { get; set; } = null!;

    public DateOnly DataLancamento { get; set; }

    public virtual ICollection<FavoritoAlbum> FavoritoAlbum { get; set; } = new List<FavoritoAlbum>();

    public virtual ICollection<Musica> Musica { get; set; } = new List<Musica>();

    public virtual ICollection<Artista> IdArtista { get; set; } = new List<Artista>();
}
