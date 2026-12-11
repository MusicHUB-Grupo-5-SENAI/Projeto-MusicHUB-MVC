
using System.ComponentModel.DataAnnotations;

namespace Projeto_MusicHUB_MVC_1.ViewModels;

public class AlterarEmailViewModel
{
    public string EmailAtual { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o novo e-mail.")]
    [EmailAddress(ErrorMessage = "Informe um endereço de e-mail válido.")]
    [StringLength(150, ErrorMessage = "O e-mail deve possuir no máximo 150 caracteres.")]
    public string NovoEmail { get; set; } = string.Empty;
}
