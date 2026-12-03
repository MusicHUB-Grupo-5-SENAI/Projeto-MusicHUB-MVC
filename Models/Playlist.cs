using System;
using System.Collections.Generic;

namespace Projeto_MusicHUB_MVC_1.Models;

public partial class Playlist
{
    public int IdPlaylist { get; set; }

    public string NomePlaylist { get; set; } = null!;

    public string? DescricaoPlaylist { get; set; }

    public string ImagemPlaylist { get; set; } = null!;

    public int QtdeMusica { get; set; }

    public int DuracaoSegundos { get; set; }

    public int IdUsuario { get; set; }

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;

    public virtual ICollection<PlaylistMusica> PlaylistMusica { get; set; } = new List<PlaylistMusica>();
}
