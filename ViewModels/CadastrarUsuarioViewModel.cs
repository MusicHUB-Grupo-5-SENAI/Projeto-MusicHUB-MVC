
using System.ComponentModel.DataAnnotations;

namespace Projeto_MusicHUB_MVC_1.ViewModels;

public class CadastrarUsuarioViewModel
{
    [Required(ErrorMessage = "Informe o nome completo.")]
    [StringLength(100, ErrorMessage = "O nome deve possuir no máximo 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Selecione o tipo de cadastro.")]
    public string TipoUsuario { get; set; } = string.Empty;

    [StringLength(20)]
    public string? Celular { get; set; }

    public DateOnly? DataNascimento { get; set; }

    [StringLength(20)]
    public string? NIF { get; set; }

    [StringLength(50, ErrorMessage = "A nacionalidade deve possuir no máximo 50 caracteres.")]
    public string? Nacionalidade { get; set; }

    public IFormFile? Foto { get; set; }

    public string Senha { get; set; } = string.Empty;
}
