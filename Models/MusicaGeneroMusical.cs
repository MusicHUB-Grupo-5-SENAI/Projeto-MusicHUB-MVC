using System;
using System.Collections.Generic;

namespace Projeto_MusicHUB_MVC_1.Models;

public partial class MusicaGeneroMusical
{
    public int IdMusicaGeneroMusical { get; set; }

    public int IdMusica { get; set; }

    public int IdGeneroMusical { get; set; }

    public virtual GeneroMusical IdGeneroMusicalNavigation { get; set; } = null!;

    public virtual Musica IdMusicaNavigation { get; set; } = null!;
}
