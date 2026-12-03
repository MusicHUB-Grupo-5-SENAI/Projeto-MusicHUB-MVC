using System;
using System.Collections.Generic;

namespace Projeto_MusicHUB_MVC_1.Models;

public partial class Musica
{
    public int IdMusica { get; set; }

    public string ImagemMusica { get; set; } = null!;

    public string ArquivoMusica { get; set; } = null!;

    public string NomeMusica { get; set; } = null!;

    public DateOnly DataLancamento { get; set; }

    public int DuracaoSegundos { get; set; }

    public int? IdAlbum { get; set; }

    public int IdAdministrador { get; set; }

    public virtual ICollection<ArtistaMusica> ArtistaMusica { get; set; } = new List<ArtistaMusica>();

    public virtual ICollection<EstacaoMusica> EstacaoMusica { get; set; } = new List<EstacaoMusica>();

    public virtual ICollection<FavoritoMusica> FavoritoMusica { get; set; } = new List<FavoritoMusica>();

    public virtual Administrador IdAdministradorNavigation { get; set; } = null!;

    public virtual Album? IdAlbumNavigation { get; set; }

    public virtual ICollection<MusicaGeneroMusical> MusicaGeneroMusical { get; set; } = new List<MusicaGeneroMusical>();

    public virtual ICollection<PlaylistMusica> PlaylistMusica { get; set; } = new List<PlaylistMusica>();

    public virtual ICollection<UsuarioMusica> UsuarioMusica { get; set; } = new List<UsuarioMusica>();
}
