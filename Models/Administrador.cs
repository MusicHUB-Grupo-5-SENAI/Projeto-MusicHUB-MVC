using System;
using System.Collections.Generic;

namespace Projeto_MusicHUB_MVC_1.Models;

public partial class Administrador
{
    public int IdAdministrador { get; set; }

    public string LoginAdm { get; set; } = null!;

    public string SenhaHash { get; set; } = null!;

    public int NivelAcesso { get; set; }

    public virtual ICollection<Album> Album { get; set; } = new List<Album>();

    public virtual ICollection<Artista> Artista { get; set; } = new List<Artista>();

    public virtual ICollection<Estacao> Estacao { get; set; } = new List<Estacao>();

    public virtual ICollection<Musica> Musica { get; set; } = new List<Musica>();

    public virtual ICollection<Usuario> Usuario { get; set; } = new List<Usuario>();
}
