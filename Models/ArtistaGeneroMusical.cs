using System;
using System.Collections.Generic;

namespace Projeto_MusicHUB_MVC_1.Models;

public partial class ArtistaGeneroMusical
{
    public int IdArtistaGeneroMusical { get; set; }

    public int IdArtista { get; set; }

    public int IdGeneroMusical { get; set; }

    public virtual Artista IdArtistaNavigation { get; set; } = null!;

    public virtual GeneroMusical IdGeneroMusicalNavigation { get; set; } = null!;
}
