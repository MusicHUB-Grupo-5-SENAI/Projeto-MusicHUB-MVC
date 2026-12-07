using System;
using System.Collections.Generic;

namespace Projeto_MusicHUB_MVC_1.Models;

public partial class Usuario
{
    public int IdUsuario { get; set; }
    public virtual Administrador? Administrador { get; set; }
    public virtual Artista? Artista { get; set; }

    public string Nome { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string SenhaHash { get; set; } = null!;

    public DateTime DataCadastro { get; set; }

    public string? ImagemUsuario { get; set; }

    public bool Excluido { get; set; }

    public virtual ICollection<FavoritoAlbum> FavoritoAlbum { get; set; } = new List<FavoritoAlbum>();

    public virtual ICollection<FavoritoArtista> FavoritoArtista { get; set; } = new List<FavoritoArtista>();

    public virtual ICollection<FavoritoMusica> FavoritoMusica { get; set; } = new List<FavoritoMusica>();

    public virtual Administrador? IdAdministradorNavigation { get; set; }

    public virtual ICollection<Playlist> Playlist { get; set; } = new List<Playlist>();

    public virtual ICollection<UsuarioMusica> UsuarioMusica { get; set; } = new List<UsuarioMusica>();
}
