using System;
using System.Collections.Generic;

namespace Projeto_MusicHUB_MVC_1.Models;

public partial class FavoritoArtista
{
    public int IdFavoritoArtista { get; set; }

    public int IdUsuario { get; set; }

    public int IdArtista { get; set; }

    public virtual Artista IdArtistaNavigation { get; set; } = null!;

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
