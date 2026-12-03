using System;
using System.Collections.Generic;

namespace Projeto_MusicHUB_MVC_1.Models;

public partial class ArtistaAlbum
{
    public int IdArtistaAlbum { get; set; }

    public int IdArtista { get; set; }

    public int IdAlbum { get; set; }

    public virtual Album IdAlbumNavigation { get; set; } = null!;

    public virtual Artista IdArtistaNavigation { get; set; } = null!;
}
