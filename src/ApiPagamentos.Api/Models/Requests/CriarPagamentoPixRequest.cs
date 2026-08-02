using System.ComponentModel.DataAnnotations;

namespace ApiPagamentos.Api.Models.Requests;

public class CriarPagamentoPixRequest
{
    /// <example>49.90</example>
    [Required(ErrorMessage = "O valor é obrigatório.")]
    [Range(0.01, 50000, ErrorMessage = "O valor deve estar entre R$ 0,01 e R$ 50.000,00.")]
    public decimal Valor { get; set; }

    /// <example>Pedido 1001</example>
    [Required(ErrorMessage = "A descrição é obrigatória.")]
    [StringLength(120, MinimumLength = 3, ErrorMessage = "A descrição deve ter entre 3 e 120 caracteres.")]
    public string Descricao { get; set; } = string.Empty;

    /// <summary>Id do pedido no sistema de origem, usado para conciliação.</summary>
    /// <example>PEDIDO-1001</example>
    [StringLength(60, ErrorMessage = "A referência externa deve ter no máximo 60 caracteres.")]
    public string? ReferenciaExterna { get; set; }

    [Required(ErrorMessage = "Os dados do pagador são obrigatórios.")]
    public PagadorRequest Pagador { get; set; } = new();
}
