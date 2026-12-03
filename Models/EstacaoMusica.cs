using System;
using System.Collections.Generic;

namespace Projeto_MusicHUB_MVC_1.Models;

public partial class EstacaoMusica
{
    public int IdEstacaoMusica { get; set; }

    public int IdEstacao { get; set; }

    public int IdMusica { get; set; }

    public virtual Estacao IdEstacaoNavigation { get; set; } = null!;

    public virtual Musica IdMusicaNavigation { get; set; } = null!;
}
