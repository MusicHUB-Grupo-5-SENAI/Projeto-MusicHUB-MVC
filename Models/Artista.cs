using System;
using System.Collections.Generic;

namespace Projeto_MusicHUB_MVC_1.Models;

public partial class Artista
{
    public int IdArtista { get; set; }
    public string NomeArtista { get; set; } = null!;

    //+++
    public string Email { get; set; } = null!;
    public string SenhaHash { get; set; } = null!;
    public DateTime DataCadastro { get; set; }
    //+++
    
    public string ImagemArtista { get; set; } = null!;

    public int Seguidor { get; set; }

    public int IdAdministrador { get; set; }

    public virtual ICollection<ArtistaAlbum> ArtistaAlbum { get; set; } = new List<ArtistaAlbum>();

    public virtual ICollection<ArtistaGeneroMusical> ArtistaGeneroMusical { get; set; } = new List<ArtistaGeneroMusical>();

    public virtual ICollection<ArtistaMusica> ArtistaMusica { get; set; } = new List<ArtistaMusica>();

    public virtual ICollection<FavoritoArtista> FavoritoArtista { get; set; } = new List<FavoritoArtista>();

    public virtual Administrador IdAdministradorNavigation { get; set; } = null!;
}
