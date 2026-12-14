using System;
using System.Collections.Generic;

namespace Projeto_MusicHUB_MVC_1.Models;

public partial class Playlist
{
    public int IdPlaylist { get; set; }

    public string NomePlaylist { get; set; } = null!;

    public string? DescricaoPlaylist { get; set; }

    public string ImagemPlaylist { get; set; } = null!;

    public int IdOuvinte { get; set; }

    public virtual Ouvinte IdOuvinteNavigation { get; set; } = null!;

    public virtual ICollection<Musica> IdMusica { get; set; } = new List<Musica>();
}
