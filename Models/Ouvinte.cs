using System;
using System.Collections.Generic;

namespace Projeto_MusicHUB_MVC_1.Models;

public partial class Ouvinte
{
    public int IdOuvinte { get; set; }

    public string? Celular { get; set; }

    public DateOnly? DataNascimento { get; set; }

    public int IdUsuario { get; set; }

    public virtual ICollection<FavoritoAlbum> FavoritoAlbum { get; set; } = new List<FavoritoAlbum>();

    public virtual ICollection<FavoritoArtista> FavoritoArtista { get; set; } = new List<FavoritoArtista>();

    public virtual ICollection<FavoritoEstacao> FavoritoEstacao { get; set; } = new List<FavoritoEstacao>();

    public virtual ICollection<FavoritoMusica> FavoritoMusica { get; set; } = new List<FavoritoMusica>();

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;

    public virtual ICollection<Playlist> Playlist { get; set; } = new List<Playlist>();
}
