using System;
using System.Collections.Generic;

namespace Projeto_MusicHUB_MVC_1.Models;

public partial class Estacao
{
    public int IdEstacao { get; set; }

    public string NomeEstacao { get; set; } = null!;

    public int DuracaoSegundos { get; set; }

    public int QtdeMusica { get; set; }

    public string ImagemEstacao { get; set; } = null!;

    public int IdAdministrador { get; set; }

    public virtual ICollection<EstacaoGeneroMusical> EstacaoGeneroMusical { get; set; } = new List<EstacaoGeneroMusical>();

    public virtual ICollection<EstacaoMusica> EstacaoMusica { get; set; } = new List<EstacaoMusica>();

    public virtual Administrador IdAdministradorNavigation { get; set; } = null!;
}
