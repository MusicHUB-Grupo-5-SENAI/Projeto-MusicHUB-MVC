using System;
using System.Collections.Generic;

namespace Projeto_MusicHUB_MVC_1.Models;

public partial class PlaylistMusica
{
    public int IdPlaylistMusica { get; set; }

    public int IdMusica { get; set; }

    public int IdPlaylist { get; set; }

    public virtual Musica IdMusicaNavigation { get; set; } = null!;

    public virtual Playlist IdPlaylistNavigation { get; set; } = null!;
}
