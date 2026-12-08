using System;
using System.Collections.Generic;

namespace Projeto_MusicHUB_MVC_1.Models;

public partial class FavoritoEstacao
{
    public int IdFavoritoEstacao { get; set; }

    public int IdOuvinte { get; set; }

    public int IdEstacao { get; set; }

    public virtual Estacao IdEstacaoNavigation { get; set; } = null!;

    public virtual Ouvinte IdOuvinteNavigation { get; set; } = null!;
}
