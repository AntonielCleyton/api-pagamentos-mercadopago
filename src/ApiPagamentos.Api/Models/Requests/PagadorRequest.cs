using System.ComponentModel.DataAnnotations;

namespace ApiPagamentos.Api.Models.Requests;

public class PagadorRequest
{
    /// <example>teste@email.com</example>
    [Required(ErrorMessage = "O e-mail do pagador é obrigatório.")]
    [EmailAddress(ErrorMessage = "E-mail em formato inválido.")]
    public string Email { get; set; } = string.Empty;

    /// <example>Joao</example>
    [Required(ErrorMessage = "O nome do pagador é obrigatório.")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 60 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    /// <example>Silva</example>
    [Required(ErrorMessage = "O sobrenome do pagador é obrigatório.")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "O sobrenome deve ter entre 2 e 60 caracteres.")]
    public string Sobrenome { get; set; } = string.Empty;

    /// <example>12345678909</example>
    [Required(ErrorMessage = "O CPF do pagador é obrigatório.")]
    [RegularExpression(@"^\d{11}$", ErrorMessage = "O CPF deve conter 11 dígitos, apenas números.")]
    public string Cpf { get; set; } = string.Empty;
}
