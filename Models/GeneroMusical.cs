using System;
using System.Collections.Generic;

namespace Projeto_MusicHUB_MVC_1.Models;

public partial class GeneroMusical
{
    public int IdGeneroMusical { get; set; }

    public string Nome { get; set; } = null!;

    public virtual ICollection<ArtistaGeneroMusical> ArtistaGeneroMusical { get; set; } = new List<ArtistaGeneroMusical>();

    public virtual ICollection<EstacaoGeneroMusical> EstacaoGeneroMusical { get; set; } = new List<EstacaoGeneroMusical>();

    public virtual ICollection<MusicaGeneroMusical> MusicaGeneroMusical { get; set; } = new List<MusicaGeneroMusical>();
}
