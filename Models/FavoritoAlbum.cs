using System;
using System.Collections.Generic;

namespace Projeto_MusicHUB_MVC_1.Models;

public partial class FavoritoAlbum
{
    public int IdFavoritoAlbum { get; set; }

    public int IdUsuario { get; set; }

    public int IdAlbum { get; set; }

    public virtual Album IdAlbumNavigation { get; set; } = null!;

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
