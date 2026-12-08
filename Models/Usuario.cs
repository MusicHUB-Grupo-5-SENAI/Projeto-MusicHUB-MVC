using System;
using System.Collections.Generic;

namespace Projeto_MusicHUB_MVC_1.Models;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public string Nome { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string SenhaHash { get; set; } = null!;

    public DateTime DataCadastro { get; set; }

    public string? ImagemUsuario { get; set; }

    public bool Excluido { get; set; }

    public virtual Administrador? Administrador { get; set; }

    public virtual Ouvinte? Ouvinte { get; set; }
}
