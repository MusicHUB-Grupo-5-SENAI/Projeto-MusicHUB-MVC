using System;
using System.Collections.Generic;

namespace Projeto_MusicHUB_MVC_1.Models;

public partial class Musica
{
    public int IdMusica { get; set; }

    public string ImagemMusica { get; set; } = null!;

    public string ArquivoMusica { get; set; } = null!;

    public string NomeMusica { get; set; } = null!;

    public DateOnly DataLancamento { get; set; }

    public int DuracaoSegundos { get; set; }

    public int? IdAlbum { get; set; }

    public virtual ICollection<FavoritoMusica> FavoritoMusica { get; set; } = new List<FavoritoMusica>();

    public virtual Album? IdAlbumNavigation { get; set; }

    public virtual ICollection<Artista> IdArtista { get; set; } = new List<Artista>();

    public virtual ICollection<Estacao> IdEstacao { get; set; } = new List<Estacao>();

    public virtual ICollection<GeneroMusical> IdGeneroMusical { get; set; } = new List<GeneroMusical>();

    public virtual ICollection<Playlist> IdPlaylist { get; set; } = new List<Playlist>();

}
