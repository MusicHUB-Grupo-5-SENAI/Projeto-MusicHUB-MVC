
using System.ComponentModel.DataAnnotations;

namespace Projeto_MusicHUB_MVC_1.ViewModels;

public class AlterarSenhaViewModel
{
    [Required(ErrorMessage = "Informe sua senha atual.")]
    public string SenhaAtual { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a nova senha.")]
    [MinLength(8, ErrorMessage = "A senha deve possuir pelo menos 8 caracteres.")]
    public string NovaSenha { get; set; } = string.Empty;

    [Required(ErrorMessage = "Confirme sua nova senha.")]
    [Compare(nameof(NovaSenha), ErrorMessage = "As senhas não coincidem.")]
    public string ConfirmarNovaSenha { get; set; } = string.Empty;
}
