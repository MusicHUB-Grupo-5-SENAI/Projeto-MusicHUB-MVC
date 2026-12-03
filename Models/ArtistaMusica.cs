using System;
using System.Collections.Generic;

namespace Projeto_MusicHUB_MVC_1.Models;

public partial class ArtistaMusica
{
    public int IdArtistaMusica { get; set; }

    public int IdArtista { get; set; }

    public int IdMusica { get; set; }

    public virtual Artista IdArtistaNavigation { get; set; } = null!;

    public virtual Musica IdMusicaNavigation { get; set; } = null!;
}
