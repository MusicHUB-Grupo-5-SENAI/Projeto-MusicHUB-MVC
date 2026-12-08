using System;
using System.Collections.Generic;

namespace Projeto_MusicHUB_MVC_1.Models;

public partial class FavoritoMusica
{
    public int IdFavoritoMusica { get; set; }

    public int IdOuvinte { get; set; }

    public int IdMusica { get; set; }

    public virtual Musica IdMusicaNavigation { get; set; } = null!;

    public virtual Ouvinte IdOuvinteNavigation { get; set; } = null!;
}
