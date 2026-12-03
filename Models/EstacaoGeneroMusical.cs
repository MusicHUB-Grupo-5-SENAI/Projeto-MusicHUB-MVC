using System;
using System.Collections.Generic;

namespace Projeto_MusicHUB_MVC_1.Models;

public partial class EstacaoGeneroMusical
{
    public int IdEstacaoGeneroMusical { get; set; }

    public int IdEstacao { get; set; }

    public int IdGeneroMusical { get; set; }

    public virtual Estacao IdEstacaoNavigation { get; set; } = null!;

    public virtual GeneroMusical IdGeneroMusicalNavigation { get; set; } = null!;
}
