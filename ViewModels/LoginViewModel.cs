using System.ComponentModel.DataAnnotations;

namespace Projeto_MusicHUB_MVC_1.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Informe o e-mail ou login.")]
    public string Identificador { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a senha.")]
    public string Senha { get; set; } = string.Empty;
}