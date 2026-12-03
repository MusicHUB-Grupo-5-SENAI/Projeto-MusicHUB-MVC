using System;
using System.Collections.Generic;

namespace Projeto_MusicHUB_MVC_1.Models;

public partial class UsuarioMusica
{
    public int IdUsuarioMusica { get; set; }

    public int IdUsuario { get; set; }

    public int IdMusica { get; set; }

    public DateOnly MesAno { get; set; }

    public int QtdePlays { get; set; }

    public virtual Musica IdMusicaNavigation { get; set; } = null!;

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
